using System;
using CoachApp.Player.Contracts;

namespace CoachApp.Player.Persistence;

public interface IPlayerCosmosRepository
{
    Task<PlayerStorage> CreateAsync(PlayerStorage playerStorage);
    Task<List<PlayerStorage>> GetAllAsync();
    Task<PlayerStorage> GetPlayerAsync(string id);
    Task UpdatePlayer(string id, UpdatePlayerRequest request);
}
