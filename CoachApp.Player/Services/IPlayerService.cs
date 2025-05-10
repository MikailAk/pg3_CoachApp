using System;
using CoachApp.Player.Contracts;

namespace CoachApp.Player.Services;

public interface IPlayerService
{
    Task<PlayerResponse> CreatePlayerAsync(CreatePlayerRequest request);
    Task<int> GetPlayerCountAsync();
    Task<PlayerResponse> GetPlayerAsync(string id);
    Task UpdatePlayerAsync(string id, UpdatePlayerRequest request);
    Task<List<PlayerResponse>> GetAllPlayersAsync();
    Task DeletePlayerAsync(string id);
}
