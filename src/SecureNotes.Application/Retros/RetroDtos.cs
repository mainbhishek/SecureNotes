using System.ComponentModel.DataAnnotations;

namespace SecureNotes.Application.Retros;

public sealed class RetroBoardDto
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string JoinCode { get; init; }
    public required string Status { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required bool IsOwner { get; init; }
    public IReadOnlyList<RetroCardDto> Cards { get; init; } = Array.Empty<RetroCardDto>();
}

public sealed class RetroCardDto
{
    public required Guid Id { get; init; }
    public required string ColumnKey { get; init; }
    public required string Text { get; init; }
    public required string AuthorName { get; init; }
    public required Guid AuthorId { get; init; }
    public required int Votes { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}

public sealed class CreateRetroBoardRequest
{
    [Required, MinLength(2), MaxLength(120)]
    public string Title { get; set; } = string.Empty;
}

public sealed class AddRetroCardRequest
{
    [Required, MaxLength(32)]
    public string ColumnKey { get; set; } = "WentWell";

    [Required, MinLength(1), MaxLength(500)]
    public string Text { get; set; } = string.Empty;
}

public sealed class MoveRetroCardRequest
{
    [Required, MaxLength(32)]
    public string ColumnKey { get; set; } = "WentWell";
}