namespace SecureNotes.Application.Notifications;

public sealed class NotificationDto
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Message { get; init; }
    public required string Kind { get; init; }
    public required bool IsRead { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public Guid? RelatedNoteId { get; init; }
}

public sealed class UnreadCountDto
{
    public required int Count { get; init; }
}