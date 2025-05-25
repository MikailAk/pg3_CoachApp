using System;
using CoachApp.Player.Contracts;
using CoachApp.Player.Persistence;
using CoachApp.Player.Services.Mappers;

namespace CoachApp.Player.Services;

public class PlayerService(IPlayerCosmosRepository repository) : IPlayerService
{
    public async Task<PlayerResponse> CreatePlayerAsync(CreatePlayerRequest request)
    {
        if (await repository.NumberExistsAsync(request.Number)) throw new ArgumentException("This number is already taken");

        string id = Guid.NewGuid().ToString();
        PlayerStorage playerStorage = request.MapToStorage();
        playerStorage.id = id;
        PlayerStorage createdPlayer = await repository.CreateAsync(playerStorage);

        return createdPlayer.MapToResponse();
    }

    public async Task<int> GetPlayerCountAsync()
    {
        List<PlayerStorage> players =  await repository.GetAllAsync();
        return players.Count;
    }

    public async Task<List<PlayerResponse>> GetAllPlayersAsync() {
        List<PlayerStorage> players = await repository.GetAllAsync();

        if (players.Count < 1) throw new ArgumentException("No players found");

        return players.Select(p => p.MapToResponse()).ToList();
    }

    public async Task<PlayerResponse> GetPlayerAsync(string id)
    {
        var response = await repository.GetPlayerAsync(id);

        if (response == null) return null;

        return response.MapToResponse();
    }

    public async Task UpdatePlayerAsync(string id,UpdatePlayerRequest request)
    {
        if (request.Number == null && request.Position == null) throw new ArgumentException("Fill in atleast 1 of the 2 fields");

        if (await repository.GetPlayerAsync(id) == null) throw new KeyNotFoundException("Player you want to update doesnt exist");

        await repository.UpdateAsync(id, request);
    }

    public async Task DeletePlayerAsync(string id)
    {
        var playerToBeDeleted = await repository.GetPlayerAsync(id);

        if(playerToBeDeleted == null) throw new KeyNotFoundException("The player you want to delete doesn't exist");

        await repository.DeleteAsync(id);
    }
}
