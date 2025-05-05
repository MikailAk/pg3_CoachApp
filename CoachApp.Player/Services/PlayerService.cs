using System;
using CoachApp.Player.Contracts;

namespace CoachApp.Player.Services;

public class PlayerService : IPlayerService
{
    public Task<PlayerResponse> CreatePlayerAsync(CreatePlayerRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<List<PlayerResponse>> GetAllPlayersAsync()
    {
        throw new NotImplementedException();
    }

    public Task<PlayerResponse> GetPlayerAsync(int id)
    {
        throw new NotImplementedException();
    }
}
