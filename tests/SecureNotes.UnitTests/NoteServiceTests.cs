using FluentAssertions;
using Moq;
using SecureNotes.Application.Common.Exceptions;
using SecureNotes.Application.Common.Interfaces;
using SecureNotes.Application.Notes;
using SecureNotes.Domain.Entities;

namespace SecureNotes.UnitTests;

public class NoteServiceTests
{
    private readonly Mock<INoteRepository> _notes = new();
    private readonly NoteService _sut;

    public NoteServiceTests()
    {
        _sut = new NoteService(_notes.Object);
    }

    [Fact]
    public async Task GetMyNoteAsync_WhenNoteMissing_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var noteId = Guid.NewGuid();
        _notes.Setup(x => x.GetByIdForUserAsync(noteId, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Note?)null);

        var act = async () => await _sut.GetMyNoteAsync(userId, noteId);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_PersistsOwnerScopedNote()
    {
        var userId = Guid.NewGuid();
        Note? saved = null;

        _notes.Setup(x => x.AddAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()))
            .Callback<Note, CancellationToken>((note, _) => saved = note)
            .Returns(Task.CompletedTask);
        _notes.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync(userId, new CreateNoteRequest
        {
            Title = " Interview prep ",
            Content = " JWT + ownership "
        });

        saved.Should().NotBeNull();
        saved!.UserId.Should().Be(userId);
        saved.Title.Should().Be("Interview prep");
        result.Title.Should().Be("Interview prep");
        result.Content.Should().Be("JWT + ownership");
    }

    [Fact]
    public async Task UpdateAsync_WhenOwned_UpdatesFields()
    {
        var userId = Guid.NewGuid();
        var note = new Note
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = "Old",
            Content = "Old content",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
        };

        _notes.Setup(x => x.GetByIdForUserAsync(note.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(note);
        _notes.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _sut.UpdateAsync(userId, note.Id, new UpdateNoteRequest
        {
            Title = "New title",
            Content = "New content"
        });

        result.Title.Should().Be("New title");
        note.UpdatedAtUtc.Should().NotBeNull();
    }
}
