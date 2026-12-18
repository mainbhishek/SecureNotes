namespace SecureNotes.Application.Retros;

public interface IRetroService
{
    Task<IReadOnlyList<RetroBoardDto>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<RetroBoardDto> CreateAsync(Guid userId, CreateRetroBoardRequest request, CancellationToken cancellationToken = default);
    Task<RetroBoardDto> GetByJoinCodeAsync(Guid userId, string joinCode, CancellationToken cancellationToken = default);
    Task<RetroCardDto> AddCardAsync(Guid userId, string joinCode, AddRetroCardRequest request, CancellationToken cancellationToken = default);
    Task<RetroCardDto> VoteAsync(Guid userId, string joinCode, Guid cardId, int value, CancellationToken cancellationToken = default);
    Task<RetroCardDto> MoveAsync(Guid userId, string joinCode, Guid cardId, MoveRetroCardRequest request, CancellationToken cancellationToken = default);
    Task DeleteCardAsync(Guid userId, string joinCode, Guid cardId, CancellationToken cancellationToken = default);
    Task<RetroBoardDto> LockAsync(Guid userId, string joinCode, CancellationToken cancellationToken = default);
}