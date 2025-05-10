using System;
using CoachApp.Player.Contracts;

namespace CoachApp.Player.Services;

public interface IPlayerService
{
    Task<PlayerResponse> CreatePlayerAsync(CreatePlayerRequest request);
    Task<int> GetPlayersCountAsync();
    Task<PlayerResponse> GetPlayerAsync(string id);
    Task UpdatePlayerAsync(string id, UpdatePlayerRequest request);
}
