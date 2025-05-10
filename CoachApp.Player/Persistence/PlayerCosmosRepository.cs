using System;
using CoachApp.Player.Contracts;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;

namespace CoachApp.Player.Persistence;

public class PlayerCosmosRepository(IOptions<PlayerCosmosOptions> options) : IPlayerCosmosRepository
{
    public async Task<PlayerStorage> CreateAsync(PlayerStorage playerStorage)
    {
        var itemResponse = GetCosmosContainer().CreateItemAsync(
            item: playerStorage,
            partitionKey: new PartitionKey(playerStorage.id)
        );

        return (await itemResponse).Resource;
    }

    public async Task DeleteAsync(string idToDelete)
    {
        await GetCosmosContainer().DeleteItemAsync<PlayerStorage>(
            id: idToDelete,
            partitionKey: new PartitionKey(idToDelete)
        );
    }

    public async Task<List<PlayerStorage>> GetAllAsync()
    {
        var itemResponse = GetCosmosContainer().GetItemQueryIterator<PlayerStorage>("SELECT * FROM c");
        List<PlayerStorage> results = [];

        while(itemResponse.HasMoreResults) {
            FeedResponse<PlayerStorage> response = await itemResponse.ReadNextAsync();
            results.AddRange(response);
        }

        return results;
    }

    public async Task<PlayerStorage> GetPlayerAsync(string id)
    {
        var itemResponse = await GetCosmosContainer().ReadItemAsync<PlayerStorage>(
            id.ToString(),
            new PartitionKey(id.ToString())
        );

        return itemResponse.Resource;
    }

    public async Task UpdateAsync(string idToBeUpdated, UpdatePlayerRequest request)
    {
        await GetCosmosContainer().PatchItemAsync<PlayerStorage>(
            id : idToBeUpdated,
            partitionKey: new PartitionKey(idToBeUpdated),
            patchOperations: new[] {
                PatchOperation.Replace("/Position", request.Position),
                PatchOperation.Replace("/Number", request.Number)
            }
        );
    }

    private Container GetCosmosContainer() {
        var client = new CosmosClient(options.Value.ConnectionString);
        var database = client.GetDatabase(options.Value.DatabaseName);
        var container = database.GetContainer(options.Value.ContainerName);

       if(container == null) {
        throw new Exception("Cant find cosmos container");
       }

       return container;
    }
}
