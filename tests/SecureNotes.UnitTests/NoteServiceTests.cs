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
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<INotificationRepository> _notifications = new();
    private readonly Mock<IAppEmailSender> _email = new();
    private readonly NoteService _sut;

    public NoteServiceTests()
    {
        _email.Setup(x => x.SendAsync(It.IsAny<AppEmailMessage>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("demo.html");
        _sut = new NoteService(_notes.Object, _users.Object, _notifications.Object, _email.Object);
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
    public async Task CreateAsync_PersistsOwnerScopedNoteAndNotifies()
    {
        var userId = Guid.NewGuid();
        Note? saved = null;
        var user = new User
        {
            Id = userId,
            Email = "dev@example.com",
            DisplayName = "Dev"
        };

        _users.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _notes.Setup(x => x.AddAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()))
            .Callback<Note, CancellationToken>((note, _) => saved = note)
            .Returns(Task.CompletedTask);
        _notes.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _notifications.Setup(x => x.AddAsync(It.IsAny<AppNotification>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _notifications.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync(userId, new CreateNoteRequest
        {
            Title = " Interview prep ",
            Content = " JWT + ownership ",
            Tags = "career, jwt"
        });

        saved.Should().NotBeNull();
        saved!.UserId.Should().Be(userId);
        saved.Title.Should().Be("Interview prep");
        saved.Tags.Should().Be("career, jwt");
        result.Title.Should().Be("Interview prep");
        result.Content.Should().Be("JWT + ownership");
        _notifications.Verify(x => x.AddAsync(It.IsAny<AppNotification>(), It.IsAny<CancellationToken>()), Times.AtLeastOnce);
        _email.Verify(x => x.SendAsync(It.IsAny<AppEmailMessage>(), It.IsAny<CancellationToken>()), Times.AtLeastOnce);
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
            Content = "New content",
            Tags = "updated",
            IsPinned = true
        });

        result.Title.Should().Be("New title");
        result.IsPinned.Should().BeTrue();
        note.UpdatedAtUtc.Should().NotBeNull();
    }
}