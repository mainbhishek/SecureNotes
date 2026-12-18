using SecureNotes.Application.Common.Exceptions;
using SecureNotes.Application.Common.Interfaces;
using SecureNotes.Application.Notes;

namespace SecureNotes.Application.Notifications;

public sealed class NotificationService : INotificationService
{
    private readonly INotificationRepository _notifications;
    private readonly INoteService _notes;

    public NotificationService(INotificationRepository notifications, INoteService notes)
    {
        _notifications = notifications;
        _notes = notes;
    }

    public async Task<IReadOnlyList<NotificationDto>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // Side-effect: fire due note reminders into the inbox while the user is active.
        await _notes.GetMyNotesAsync(userId, includeArchived: true, cancellationToken: cancellationToken);

        var items = await _notifications.GetByUserAsync(userId, 50, cancellationToken);
        return items.Select(x => new NotificationDto
        {
            Id = x.Id,
            Title = x.Title,
            Message = x.Message,
            Kind = x.Kind,
            IsRead = x.IsRead,
            CreatedAtUtc = x.CreatedAtUtc,
            RelatedNoteId = x.RelatedNoteId
        }).ToList();
    }

    public async Task<UnreadCountDto> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await _notes.GetMyNotesAsync(userId, includeArchived: true, cancellationToken: cancellationToken);
        var count = await _notifications.CountUnreadAsync(userId, cancellationToken);
        return new UnreadCountDto { Count = count };
    }

    public async Task MarkReadAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken = default)
    {
        var item = await _notifications.GetByIdForUserAsync(notificationId, userId, cancellationToken)
            ?? throw new NotFoundException("Notification was not found.");
        item.IsRead = true;
        await _notifications.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkAllReadAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var items = await _notifications.GetByUserAsync(userId, 200, cancellationToken);
        foreach (var item in items.Where(x => !x.IsRead))
        {
            item.IsRead = true;
        }

        await _notifications.SaveChangesAsync(cancellationToken);
    }
}