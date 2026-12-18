using System.ComponentModel.DataAnnotations;

namespace SecureNotes.Application.Notes;

public sealed class NoteDto
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Content { get; init; }
    public required string Tags { get; init; }
    public required bool IsPinned { get; init; }
    public required bool IsArchived { get; init; }
    public DateTime? ReminderAtUtc { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public DateTime? UpdatedAtUtc { get; init; }
}

public sealed class CreateNoteRequest
{
    [Required, MinLength(1), MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(10000)]
    public string Content { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Tags { get; set; } = string.Empty;

    public bool IsPinned { get; set; }

    public DateTime? ReminderAtUtc { get; set; }
}

public sealed class UpdateNoteRequest
{
    [Required, MinLength(1), MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(10000)]
    public string Content { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Tags { get; set; } = string.Empty;

    public bool IsPinned { get; set; }

    public bool IsArchived { get; set; }

    public DateTime? ReminderAtUtc { get; set; }
}