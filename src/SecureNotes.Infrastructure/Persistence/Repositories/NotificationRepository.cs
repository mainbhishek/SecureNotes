using Microsoft.EntityFrameworkCore;
using SecureNotes.Application.Common.Interfaces;
using SecureNotes.Domain.Entities;

namespace SecureNotes.Infrastructure.Persistence.Repositories;

public sealed class NotificationRepository : INotificationRepository
{
    private readonly AppDbContext _db;

    public NotificationRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<AppNotification>> GetByUserAsync(Guid userId, int take, CancellationToken cancellationToken = default)
        => await _db.Notifications
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);

    public Task<int> CountUnreadAsync(Guid userId, CancellationToken cancellationToken = default)
        => _db.Notifications.CountAsync(x => x.UserId == userId && !x.IsRead, cancellationToken);

    public Task<AppNotification?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
        => _db.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);

    public async Task AddAsync(AppNotification notification, CancellationToken cancellationToken = default)
        => await _db.Notifications.AddAsync(notification, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}