using SecureNotes.Domain.Entities;

namespace SecureNotes.Application.Common.Interfaces;

public interface INotificationRepository
{
    Task<IReadOnlyList<AppNotification>> GetByUserAsync(Guid userId, int take, CancellationToken cancellationToken = default);
    Task<int> CountUnreadAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<AppNotification?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task AddAsync(AppNotification notification, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}