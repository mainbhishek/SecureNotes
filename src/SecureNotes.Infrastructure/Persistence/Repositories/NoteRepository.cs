using Microsoft.EntityFrameworkCore;
using SecureNotes.Application.Common.Interfaces;
using SecureNotes.Domain.Entities;

namespace SecureNotes.Infrastructure.Persistence.Repositories;

public sealed class NoteRepository : INoteRepository
{
    private readonly AppDbContext _db;

    public NoteRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Note>> GetByUserIdAsync(
        Guid userId,
        bool includeArchived,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Notes.AsNoTracking().Where(x => x.UserId == userId);
        if (!includeArchived)
        {
            query = query.Where(x => !x.IsArchived);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.Title.ToLower().Contains(term) ||
                x.Content.ToLower().Contains(term) ||
                x.Tags.ToLower().Contains(term));
        }

        return await query
            .OrderByDescending(x => x.IsPinned)
            .ThenByDescending(x => x.UpdatedAtUtc ?? x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<Note?> GetByIdForUserAsync(Guid noteId, Guid userId, CancellationToken cancellationToken = default)
        => _db.Notes.FirstOrDefaultAsync(x => x.Id == noteId && x.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<Note>> GetDueRemindersAsync(Guid userId, DateTime utcNow, CancellationToken cancellationToken = default)
        => await _db.Notes
            .Where(x => x.UserId == userId
                        && x.ReminderAtUtc != null
                        && x.ReminderAtUtc <= utcNow
                        && !x.ReminderNotified)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Note note, CancellationToken cancellationToken = default)
        => await _db.Notes.AddAsync(note, cancellationToken);

    public void Remove(Note note) => _db.Notes.Remove(note);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}