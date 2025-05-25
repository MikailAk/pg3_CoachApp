using System;
using CoachApp.Player.Contracts;

namespace CoachApp.Player.Persistence;

public interface IPlayerCosmosRepository
{
    Task<PlayerStorage> CreateAsync(PlayerStorage playerStorage);
    Task<List<PlayerStorage>> GetAllAsync();
    Task<PlayerStorage> GetPlayerAsync(string id);
    Task UpdateAsync(string id, UpdatePlayerRequest request);
    Task DeleteAsync(string id);
    Task<bool> NumberExistsAsync(int number);
}
