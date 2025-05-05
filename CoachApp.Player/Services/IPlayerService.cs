using System;
using CoachApp.Player.Contracts;

namespace CoachApp.Player.Services;

public interface IPlayerService
{
    Task<PlayerResponse> CreatePlayerAsync(CreatePlayerRequest request);
    Task<List<PlayerResponse>> GetAllPlayersAsync();
    Task<PlayerResponse> GetPlayerAsync(int id);
}
