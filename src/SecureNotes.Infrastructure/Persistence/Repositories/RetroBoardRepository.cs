using Microsoft.EntityFrameworkCore;
using SecureNotes.Application.Common.Interfaces;
using SecureNotes.Domain.Entities;

namespace SecureNotes.Infrastructure.Persistence.Repositories;

public sealed class RetroBoardRepository : IRetroBoardRepository
{
    private readonly AppDbContext _db;

    public RetroBoardRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<RetroBoard>> GetOwnedAsync(Guid ownerId, CancellationToken cancellationToken = default)
        => await _db.RetroBoards
            .AsNoTracking()
            .Where(x => x.OwnerId == ownerId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public Task<RetroBoard?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.RetroBoards.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<RetroBoard?> GetByJoinCodeAsync(string joinCode, CancellationToken cancellationToken = default)
        => _db.RetroBoards.FirstOrDefaultAsync(x => x.JoinCode == joinCode, cancellationToken);

    public Task<RetroBoard?> GetByJoinCodeWithCardsAsync(string joinCode, CancellationToken cancellationToken = default)
        => _db.RetroBoards
            .Include(x => x.Cards)
                .ThenInclude(c => c.Votes)
            .FirstOrDefaultAsync(x => x.JoinCode == joinCode, cancellationToken);

    public async Task AddAsync(RetroBoard board, CancellationToken cancellationToken = default)
        => await _db.RetroBoards.AddAsync(board, cancellationToken);

    public async Task AddCardAsync(RetroCard card, CancellationToken cancellationToken = default)
        => await _db.RetroCards.AddAsync(card, cancellationToken);

    public void RemoveCard(RetroCard card) => _db.RetroCards.Remove(card);

    public async Task AddVoteAsync(RetroVote vote, CancellationToken cancellationToken = default)
        => await _db.RetroVotes.AddAsync(vote, cancellationToken);

    public void RemoveVote(RetroVote vote) => _db.RetroVotes.Remove(vote);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}