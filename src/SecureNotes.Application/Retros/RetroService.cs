using System.Security.Cryptography;
using SecureNotes.Application.Common.Exceptions;
using SecureNotes.Application.Common.Interfaces;
using SecureNotes.Domain.Entities;

namespace SecureNotes.Application.Retros;

public sealed class RetroService : IRetroService
{
    private static readonly HashSet<string> AllowedColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        RetroColumns.WentWell,
        RetroColumns.Improve,
        RetroColumns.Actions
    };

    private readonly IRetroBoardRepository _boards;
    private readonly IUserRepository _users;
    private readonly INotificationRepository _notifications;
    private readonly IAppEmailSender _email;

    public RetroService(
        IRetroBoardRepository boards,
        IUserRepository users,
        INotificationRepository notifications,
        IAppEmailSender email)
    {
        _boards = boards;
        _users = users;
        _notifications = notifications;
        _email = email;
    }

    public async Task<IReadOnlyList<RetroBoardDto>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var boards = await _boards.GetOwnedAsync(userId, cancellationToken);
        return boards.Select(b => MapBoard(b, userId, includeCards: false)).ToList();
    }

    public async Task<RetroBoardDto> CreateAsync(Guid userId, CreateRetroBoardRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdAsync(userId, cancellationToken)
            ?? throw new UnauthorizedAppException("Your session is no longer valid. Please sign out and sign in again.");

        var board = new RetroBoard
        {
            Id = Guid.NewGuid(),
            OwnerId = userId,
            Title = request.Title.Trim(),
            JoinCode = await GenerateUniqueJoinCodeAsync(cancellationToken),
            Status = RetroStatuses.Open,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _boards.AddAsync(board, cancellationToken);
        await _boards.SaveChangesAsync(cancellationToken);

        var notification = new AppNotification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = "Retro board created",
            Message = $"\"{board.Title}\" is live. Join code: {board.JoinCode}",
            Kind = NotificationKinds.Retro,
            CreatedAtUtc = DateTime.UtcNow
        };
        await _notifications.AddAsync(notification, cancellationToken);
        await _notifications.SaveChangesAsync(cancellationToken);

        await _email.SendAsync(new AppEmailMessage
        {
            ToEmail = user.Email,
            ToName = user.DisplayName,
            Subject = $"[SecureNotes] Retro ready: {board.Title}",
            HtmlBody = $"<h1>{board.Title}</h1><p>Join code: <strong>{board.JoinCode}</strong></p>" +
                       $"<p>Share this code with your team for a live retrospective.</p>" +
                       $"<p><em>Demo email for {user.Email}. Saved locally (no SMTP).</em></p>",
            Kind = NotificationKinds.Retro
        }, cancellationToken);

        return MapBoard(board, userId, includeCards: true);
    }

    public async Task<RetroBoardDto> GetByJoinCodeAsync(Guid userId, string joinCode, CancellationToken cancellationToken = default)
    {
        var board = await GetBoardOrThrowAsync(joinCode, withCards: true, cancellationToken);
        return MapBoard(board, userId, includeCards: true);
    }

    public async Task<RetroCardDto> AddCardAsync(Guid userId, string joinCode, AddRetroCardRequest request, CancellationToken cancellationToken = default)
    {
        var board = await GetBoardOrThrowAsync(joinCode, withCards: true, cancellationToken);
        EnsureOpen(board);

        var user = await _users.GetByIdAsync(userId, cancellationToken)
            ?? throw new UnauthorizedAppException("Your session is no longer valid. Please sign out and sign in again.");

        var column = NormalizeColumn(request.ColumnKey);
        var card = new RetroCard
        {
            Id = Guid.NewGuid(),
            BoardId = board.Id,
            AuthorId = userId,
            AuthorName = "Anonymous",
            ColumnKey = column,
            Text = request.Text.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        await _boards.AddCardAsync(card, cancellationToken);
        await _boards.SaveChangesAsync(cancellationToken);
        return MapCard(card, userId);
    }

    public async Task<RetroCardDto> VoteAsync(
        Guid userId,
        string joinCode,
        Guid cardId,
        int value,
        CancellationToken cancellationToken = default)
    {
        if (value is not (RetroVoteValues.Like or RetroVoteValues.Dislike))
        {
            throw new ValidationAppException("Vote must be like (1) or dislike (-1).");
        }

        var board = await GetBoardOrThrowAsync(joinCode, withCards: true, cancellationToken);
        EnsureOpen(board);
        var card = board.Cards.FirstOrDefault(x => x.Id == cardId)
            ?? throw new NotFoundException("Card was not found.");

        var existing = card.Votes.FirstOrDefault(v => v.UserId == userId);
        if (existing is null)
        {
            var vote = new RetroVote
            {
                Id = Guid.NewGuid(),
                CardId = card.Id,
                UserId = userId,
                Value = value,
                CreatedAtUtc = DateTime.UtcNow
            };
            card.Votes.Add(vote);
            await _boards.AddVoteAsync(vote, cancellationToken);
        }
        else if (existing.Value == value)
        {
            // Same vote again → clear (toggle off). One active vote per user.
            card.Votes.Remove(existing);
            _boards.RemoveVote(existing);
        }
        else
        {
            // Switch like ↔ dislike.
            existing.Value = value;
        }

        await _boards.SaveChangesAsync(cancellationToken);
        return MapCard(card, userId);
    }

    public async Task<RetroCardDto> MoveAsync(Guid userId, string joinCode, Guid cardId, MoveRetroCardRequest request, CancellationToken cancellationToken = default)
    {
        var board = await GetBoardOrThrowAsync(joinCode, withCards: true, cancellationToken);
        EnsureOpen(board);
        var card = board.Cards.FirstOrDefault(x => x.Id == cardId)
            ?? throw new NotFoundException("Card was not found.");

        // Any participant can move cards during an open meeting (facilitation).
        card.ColumnKey = NormalizeColumn(request.ColumnKey);
        await _boards.SaveChangesAsync(cancellationToken);
        return MapCard(card, userId);
    }

    public async Task DeleteCardAsync(Guid userId, string joinCode, Guid cardId, CancellationToken cancellationToken = default)
    {
        var board = await GetBoardOrThrowAsync(joinCode, withCards: true, cancellationToken);
        EnsureOpen(board);
        var card = board.Cards.FirstOrDefault(x => x.Id == cardId)
            ?? throw new NotFoundException("Card was not found.");

        if (card.AuthorId != userId && board.OwnerId != userId)
        {
            throw new ForbiddenAppException("Only the author or board owner can delete this card.");
        }

        _boards.RemoveCard(card);
        await _boards.SaveChangesAsync(cancellationToken);
    }

    public async Task<RetroBoardDto> LockAsync(Guid userId, string joinCode, CancellationToken cancellationToken = default)
    {
        var board = await GetBoardOrThrowAsync(joinCode, withCards: true, cancellationToken);
        if (board.OwnerId != userId)
        {
            throw new ForbiddenAppException("Only the board owner can lock the retrospective.");
        }

        board.Status = RetroStatuses.Locked;
        await _boards.SaveChangesAsync(cancellationToken);
        return MapBoard(board, userId, includeCards: true);
    }

    private async Task<RetroBoard> GetBoardOrThrowAsync(string joinCode, bool withCards, CancellationToken cancellationToken)
    {
        var normalized = NormalizeJoinCode(joinCode);
        var board = withCards
            ? await _boards.GetByJoinCodeWithCardsAsync(normalized, cancellationToken)
            : await _boards.GetByJoinCodeAsync(normalized, cancellationToken);

        if (board is null)
        {
            throw new NotFoundException("Retro board was not found.");
        }

        return board;
    }

    private static void EnsureOpen(RetroBoard board)
    {
        if (board.Status == RetroStatuses.Locked)
        {
            throw new ConflictException("This retrospective is locked.");
        }
    }

    private async Task<string> GenerateUniqueJoinCodeAsync(CancellationToken cancellationToken)
    {
        for (var i = 0; i < 12; i++)
        {
            var code = Convert.ToHexString(RandomNumberGenerator.GetBytes(3));
            var existing = await _boards.GetByJoinCodeAsync(code, cancellationToken);
            if (existing is null)
            {
                return code;
            }
        }

        throw new ConflictException("Unable to allocate a join code.");
    }

    private static string NormalizeJoinCode(string joinCode)
        => (joinCode ?? string.Empty).Trim().ToUpperInvariant();

    private static string NormalizeColumn(string columnKey)
    {
        if (!AllowedColumns.Contains(columnKey))
        {
            throw new ValidationAppException("Invalid retrospective column.");
        }

        return AllowedColumns.First(x => x.Equals(columnKey, StringComparison.OrdinalIgnoreCase));
    }

    private static RetroBoardDto MapBoard(RetroBoard board, Guid userId, bool includeCards) => new()
    {
        Id = board.Id,
        Title = board.Title,
        JoinCode = board.JoinCode,
        Status = board.Status,
        CreatedAtUtc = board.CreatedAtUtc,
        IsOwner = board.OwnerId == userId,
        Cards = includeCards
            ? board.Cards.OrderBy(x => x.CreatedAtUtc).Select(c => MapCard(c, userId)).ToList()
            : Array.Empty<RetroCardDto>()
    };

    private static RetroCardDto MapCard(RetroCard card, Guid viewerId)
    {
        var votes = card.Votes ?? Array.Empty<RetroVote>();
        var mine = votes.FirstOrDefault(v => v.UserId == viewerId);
        return new RetroCardDto
        {
            Id = card.Id,
            ColumnKey = card.ColumnKey,
            Text = card.Text,
            Likes = votes.Count(v => v.Value == RetroVoteValues.Like),
            Dislikes = votes.Count(v => v.Value == RetroVoteValues.Dislike),
            MyVote = mine?.Value,
            AuthorId = card.AuthorId,
            IsMine = card.AuthorId == viewerId,
            CreatedAtUtc = card.CreatedAtUtc
        };
    }
}