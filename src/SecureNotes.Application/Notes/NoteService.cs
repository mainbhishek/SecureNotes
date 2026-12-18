using System.Net;
using SecureNotes.Application.Common.Exceptions;
using SecureNotes.Application.Common.Interfaces;
using SecureNotes.Domain.Entities;

namespace SecureNotes.Application.Notes;

public sealed class NoteService : INoteService
{
    private readonly INoteRepository _notes;
    private readonly IUserRepository _users;
    private readonly INotificationRepository _notifications;
    private readonly IAppEmailSender _email;

    public NoteService(
        INoteRepository notes,
        IUserRepository users,
        INotificationRepository notifications,
        IAppEmailSender email)
    {
        _notes = notes;
        _users = users;
        _notifications = notifications;
        _email = email;
    }

    public async Task<IReadOnlyList<NoteDto>> GetMyNotesAsync(
        Guid userId,
        bool includeArchived = false,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        await RequireUserAsync(userId, cancellationToken);
        await ProcessDueRemindersAsync(userId, cancellationToken);
        var notes = await _notes.GetByUserIdAsync(userId, includeArchived, search, cancellationToken);
        return notes.Select(Map).ToList();
    }

    public async Task<NoteDto> GetMyNoteAsync(Guid userId, Guid noteId, CancellationToken cancellationToken = default)
    {
        var note = await GetOwnedNoteOrThrowAsync(userId, noteId, cancellationToken);
        return Map(note);
    }

    public async Task<NoteDto> CreateAsync(Guid userId, CreateNoteRequest request, CancellationToken cancellationToken = default)
    {
        var user = await RequireUserAsync(userId, cancellationToken);

        var note = new Note
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = request.Title.Trim(),
            Content = request.Content.Trim(),
            Tags = NormalizeTags(request.Tags),
            IsPinned = request.IsPinned,
            ReminderAtUtc = request.ReminderAtUtc,
            ReminderNotified = false,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _notes.AddAsync(note, cancellationToken);
        await _notes.SaveChangesAsync(cancellationToken);

        await NotifyAsync(
            user,
            "Note created",
            $"\"{note.Title}\" was saved to your private workspace.",
            NotificationKinds.Note,
            note.Id,
            cancellationToken);

        if (note.ReminderAtUtc is not null)
        {
            await NotifyAsync(
                user,
                "Reminder scheduled",
                $"Reminder for \"{note.Title}\" at {note.ReminderAtUtc:u} UTC.",
                NotificationKinds.Reminder,
                note.Id,
                cancellationToken);
        }

        return Map(note);
    }

    public async Task<NoteDto> UpdateAsync(Guid userId, Guid noteId, UpdateNoteRequest request, CancellationToken cancellationToken = default)
    {
        var note = await GetOwnedNoteOrThrowAsync(userId, noteId, cancellationToken);
        var previousReminder = note.ReminderAtUtc;

        note.Title = request.Title.Trim();
        note.Content = request.Content.Trim();
        note.Tags = NormalizeTags(request.Tags);
        note.IsPinned = request.IsPinned;
        note.IsArchived = request.IsArchived;
        note.ReminderAtUtc = request.ReminderAtUtc;
        if (request.ReminderAtUtc != previousReminder)
        {
            note.ReminderNotified = false;
        }

        note.UpdatedAtUtc = DateTime.UtcNow;
        await _notes.SaveChangesAsync(cancellationToken);

        if (request.ReminderAtUtc is not null && request.ReminderAtUtc != previousReminder)
        {
            var user = await _users.GetByIdAsync(userId, cancellationToken);
            if (user is not null)
            {
                await NotifyAsync(
                    user,
                    "Reminder updated",
                    $"Reminder for \"{note.Title}\" at {note.ReminderAtUtc:u} UTC.",
                    NotificationKinds.Reminder,
                    note.Id,
                    cancellationToken);
            }
        }

        return Map(note);
    }

    public async Task DeleteAsync(Guid userId, Guid noteId, CancellationToken cancellationToken = default)
    {
        var note = await GetOwnedNoteOrThrowAsync(userId, noteId, cancellationToken);
        _notes.Remove(note);
        await _notes.SaveChangesAsync(cancellationToken);
    }

    private async Task ProcessDueRemindersAsync(Guid userId, CancellationToken cancellationToken)
    {
        var due = await _notes.GetDueRemindersAsync(userId, DateTime.UtcNow, cancellationToken);
        if (due.Count == 0)
        {
            return;
        }

        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return;
        }

        foreach (var note in due)
        {
            note.ReminderNotified = true;
            await NotifyAsync(
                user,
                "Reminder due",
                $"\"{note.Title}\" is due now.",
                NotificationKinds.Reminder,
                note.Id,
                cancellationToken);
        }

        await _notes.SaveChangesAsync(cancellationToken);
    }

    private async Task NotifyAsync(
        User user,
        string title,
        string message,
        string kind,
        Guid? relatedNoteId,
        CancellationToken cancellationToken)
    {
        var notification = new AppNotification
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Title = title,
            Message = message,
            Kind = kind,
            IsRead = false,
            CreatedAtUtc = DateTime.UtcNow,
            RelatedNoteId = relatedNoteId
        };

        await _notifications.AddAsync(notification, cancellationToken);
        await _notifications.SaveChangesAsync(cancellationToken);

        var html = $"<!DOCTYPE html><html><body><h1>{WebUtility.HtmlEncode(title)}</h1>" +
                   $"<p>{WebUtility.HtmlEncode(message)}</p>" +
                   $"<p><em>SecureNotes demo email for {WebUtility.HtmlEncode(user.Email)}. Saved locally (no SMTP).</em></p>" +
                   "</body></html>";

        await _email.SendAsync(new AppEmailMessage
        {
            ToEmail = user.Email,
            ToName = user.DisplayName,
            Subject = $"[SecureNotes] {title}",
            HtmlBody = html,
            Kind = kind
        }, cancellationToken);
    }

    private async Task<User> RequireUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            throw new UnauthorizedAppException("Your session is no longer valid. Please sign out and sign in again.");
        }

        return user;
    }

    private async Task<Note> GetOwnedNoteOrThrowAsync(Guid userId, Guid noteId, CancellationToken cancellationToken)
    {
        var note = await _notes.GetByIdForUserAsync(noteId, userId, cancellationToken);
        if (note is null)
        {
            throw new NotFoundException("Note was not found.");
        }

        return note;
    }

    private static string NormalizeTags(string? tags)
        => string.IsNullOrWhiteSpace(tags)
            ? string.Empty
            : string.Join(", ", tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(8));

    private static NoteDto Map(Note note) => new()
    {
        Id = note.Id,
        Title = note.Title,
        Content = note.Content,
        Tags = note.Tags,
        IsPinned = note.IsPinned,
        IsArchived = note.IsArchived,
        ReminderAtUtc = note.ReminderAtUtc,
        CreatedAtUtc = note.CreatedAtUtc,
        UpdatedAtUtc = note.UpdatedAtUtc
    };
}