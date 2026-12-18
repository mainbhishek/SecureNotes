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

    public async Task<IReadOnlyList<Note>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _db.Notes
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.UpdatedAtUtc ?? x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public Task<Note?> GetByIdForUserAsync(Guid noteId, Guid userId, CancellationToken cancellationToken = default)
        => _db.Notes.FirstOrDefaultAsync(x => x.Id == noteId && x.UserId == userId, cancellationToken);

    public async Task AddAsync(Note note, CancellationToken cancellationToken = default)
        => await _db.Notes.AddAsync(note, cancellationToken);

    public void Remove(Note note) => _db.Notes.Remove(note);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}
