namespace SecureNotes.Domain.Entities;

public class AppNotification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Kind { get; set; } = NotificationKinds.Info;
    public bool IsRead { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public Guid? RelatedNoteId { get; set; }

    public User User { get; set; } = null!;
}

public static class NotificationKinds
{
    public const string Info = "Info";
    public const string Reminder = "Reminder";
    public const string Note = "Note";
    public const string Retro = "Retro";
}