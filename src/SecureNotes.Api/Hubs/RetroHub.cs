using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SecureNotes.Api.Extensions;
using SecureNotes.Application.Retros;

namespace SecureNotes.Api.Hubs;

[Authorize]
public sealed class RetroHub : Hub
{
    private readonly IRetroService _retros;

    public RetroHub(IRetroService retros)
    {
        _retros = retros;
    }

    public async Task JoinBoard(string joinCode)
    {
        var userId = Context.User!.GetUserId();
        var board = await _retros.GetByJoinCodeAsync(userId, joinCode);
        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(board.JoinCode));
        await Clients.Caller.SendAsync("BoardSnapshot", board);
    }

    public async Task AddCard(string joinCode, string columnKey, string text)
    {
        var userId = Context.User!.GetUserId();
        var card = await _retros.AddCardAsync(userId, joinCode, new AddRetroCardRequest
        {
            ColumnKey = columnKey,
            Text = text
        });
        await Clients.OthersInGroup(GroupName(joinCode)).SendAsync("CardAdded", WithoutMyVote(card));
        await Clients.Caller.SendAsync("CardAdded", card);
    }

    public async Task VoteCard(string joinCode, Guid cardId, int value)
    {
        var userId = Context.User!.GetUserId();
        var card = await _retros.VoteAsync(userId, joinCode, cardId, value);
        await Clients.OthersInGroup(GroupName(joinCode)).SendAsync("CardUpdated", WithoutMyVote(card));
        await Clients.Caller.SendAsync("CardUpdated", card);
    }

    public async Task MoveCard(string joinCode, Guid cardId, string columnKey)
    {
        var userId = Context.User!.GetUserId();
        var card = await _retros.MoveAsync(userId, joinCode, cardId, new MoveRetroCardRequest
        {
            ColumnKey = columnKey
        });
        await Clients.Group(GroupName(joinCode)).SendAsync("CardUpdated", WithoutMyVote(card));
    }

    public async Task DeleteCard(string joinCode, Guid cardId)
    {
        var userId = Context.User!.GetUserId();
        await _retros.DeleteCardAsync(userId, joinCode, cardId);
        await Clients.Group(GroupName(joinCode)).SendAsync("CardDeleted", cardId);
    }

    public async Task LockBoard(string joinCode)
    {
        var userId = Context.User!.GetUserId();
        var board = await _retros.LockAsync(userId, joinCode);
        await Clients.Group(GroupName(joinCode)).SendAsync("BoardLocked", board);
    }

    private static string GroupName(string joinCode) => $"retro:{joinCode.Trim().ToUpperInvariant()}";

    private static RetroCardDto WithoutMyVote(RetroCardDto card) => new()
    {
        Id = card.Id,
        ColumnKey = card.ColumnKey,
        Text = card.Text,
        Likes = card.Likes,
        Dislikes = card.Dislikes,
        MyVote = null,
        AuthorId = card.AuthorId,
        IsMine = false,
        CreatedAtUtc = card.CreatedAtUtc
    };
}
