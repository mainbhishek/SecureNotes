using SecureNotes.Domain.Entities;

namespace SecureNotes.Application.Common.Interfaces;

public interface INoteRepository
{
    Task<IReadOnlyList<Note>> GetByUserIdAsync(Guid userId, bool includeArchived, string? search, CancellationToken cancellationToken = default);
    Task<Note?> GetByIdForUserAsync(Guid noteId, Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Note>> GetDueRemindersAsync(Guid userId, DateTime utcNow, CancellationToken cancellationToken = default);
    Task AddAsync(Note note, CancellationToken cancellationToken = default);
    void Remove(Note note);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}