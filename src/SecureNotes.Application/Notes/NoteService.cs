using SecureNotes.Application.Common.Exceptions;
using SecureNotes.Application.Common.Interfaces;
using SecureNotes.Domain.Entities;

namespace SecureNotes.Application.Notes;

public sealed class NoteService : INoteService
{
    private readonly INoteRepository _notes;

    public NoteService(INoteRepository notes)
    {
        _notes = notes;
    }

    public async Task<IReadOnlyList<NoteDto>> GetMyNotesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var notes = await _notes.GetByUserIdAsync(userId, cancellationToken);
        return notes.Select(Map).ToList();
    }

    public async Task<NoteDto> GetMyNoteAsync(Guid userId, Guid noteId, CancellationToken cancellationToken = default)
    {
        var note = await GetOwnedNoteOrThrowAsync(userId, noteId, cancellationToken);
        return Map(note);
    }

    public async Task<NoteDto> CreateAsync(Guid userId, CreateNoteRequest request, CancellationToken cancellationToken = default)
    {
        var note = new Note
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = request.Title.Trim(),
            Content = request.Content.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        await _notes.AddAsync(note, cancellationToken);
        await _notes.SaveChangesAsync(cancellationToken);
        return Map(note);
    }

    public async Task<NoteDto> UpdateAsync(Guid userId, Guid noteId, UpdateNoteRequest request, CancellationToken cancellationToken = default)
    {
        var note = await GetOwnedNoteOrThrowAsync(userId, noteId, cancellationToken);
        note.Title = request.Title.Trim();
        note.Content = request.Content.Trim();
        note.UpdatedAtUtc = DateTime.UtcNow;

        await _notes.SaveChangesAsync(cancellationToken);
        return Map(note);
    }

    public async Task DeleteAsync(Guid userId, Guid noteId, CancellationToken cancellationToken = default)
    {
        var note = await GetOwnedNoteOrThrowAsync(userId, noteId, cancellationToken);
        _notes.Remove(note);
        await _notes.SaveChangesAsync(cancellationToken);
    }

    private async Task<Note> GetOwnedNoteOrThrowAsync(Guid userId, Guid noteId, CancellationToken cancellationToken)
    {
        var note = await _notes.GetByIdForUserAsync(noteId, userId, cancellationToken);
        if (note is null)
        {
            // Same response whether missing or belonging to someone else — no IDOR leak.
            throw new NotFoundException("Note was not found.");
        }

        return note;
    }

    private static NoteDto Map(Note note) => new()
    {
        Id = note.Id,
        Title = note.Title,
        Content = note.Content,
        CreatedAtUtc = note.CreatedAtUtc,
        UpdatedAtUtc = note.UpdatedAtUtc
    };
}
