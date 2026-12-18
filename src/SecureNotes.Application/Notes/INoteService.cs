namespace SecureNotes.Application.Notes;

public interface INoteService
{
    Task<IReadOnlyList<NoteDto>> GetMyNotesAsync(Guid userId, bool includeArchived = false, string? search = null, CancellationToken cancellationToken = default);
    Task<NoteDto> GetMyNoteAsync(Guid userId, Guid noteId, CancellationToken cancellationToken = default);
    Task<NoteDto> CreateAsync(Guid userId, CreateNoteRequest request, CancellationToken cancellationToken = default);
    Task<NoteDto> UpdateAsync(Guid userId, Guid noteId, UpdateNoteRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid userId, Guid noteId, CancellationToken cancellationToken = default);
}