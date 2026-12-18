using SecureNotes.Domain.Entities;

namespace SecureNotes.Application.Common.Interfaces;

public interface IRetroBoardRepository
{
    Task<IReadOnlyList<RetroBoard>> GetOwnedAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<RetroBoard?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<RetroBoard?> GetByJoinCodeAsync(string joinCode, CancellationToken cancellationToken = default);
    Task<RetroBoard?> GetByJoinCodeWithCardsAsync(string joinCode, CancellationToken cancellationToken = default);
    Task AddAsync(RetroBoard board, CancellationToken cancellationToken = default);
    Task AddCardAsync(RetroCard card, CancellationToken cancellationToken = default);
    void RemoveCard(RetroCard card);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}