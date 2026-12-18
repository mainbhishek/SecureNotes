namespace SecureNotes.Domain.Entities;

public class RetroBoard
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string JoinCode { get; set; } = string.Empty;
    public string Status { get; set; } = RetroStatuses.Open;
    public DateTime CreatedAtUtc { get; set; }

    public User Owner { get; set; } = null!;
    public ICollection<RetroCard> Cards { get; set; } = new List<RetroCard>();
}

public class RetroCard
{
    public Guid Id { get; set; }
    public Guid BoardId { get; set; }
    public Guid AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string ColumnKey { get; set; } = RetroColumns.WentWell;
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }

    public RetroBoard Board { get; set; } = null!;
    public ICollection<RetroVote> Votes { get; set; } = new List<RetroVote>();
}

public class RetroVote
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public Guid UserId { get; set; }
    /// <summary>1 = like, -1 = dislike.</summary>
    public int Value { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public RetroCard Card { get; set; } = null!;
}

public static class RetroVoteValues
{
    public const int Like = 1;
    public const int Dislike = -1;
}

public static class RetroStatuses
{
    public const string Open = "Open";
    public const string Locked = "Locked";
}

public static class RetroColumns
{
    public const string WentWell = "WentWell";
    public const string Improve = "Improve";
    public const string Actions = "Actions";
}