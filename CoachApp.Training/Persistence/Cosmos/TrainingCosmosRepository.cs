using System;
using System.ComponentModel;
using CoachApp.Training.Contracts;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using Container = Microsoft.Azure.Cosmos.Container;

namespace CoachApp.Training.Persistence;

public class TrainingCosmosRepository(IOptions<TrainingCosmosOptions> options) : ITrainingCosmosRepository
{
    public async Task<bool> CheckIfTrainingExistsAsync(DateTime date)
    {
        var queryDefinition = new QueryDefinition("SELECT VALUE COUNT(1) FROM c WHERE c.Date = @date")
            .WithParameter("@date", date);

        var container = GetCosmosContainer();
        var iterator = container.GetItemQueryIterator<int>(queryDefinition);

        if (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            return response.Resource.FirstOrDefault() > 0;
        }

        return false;
    }

    public async Task<TrainingStorage> CreateAsync(TrainingStorage storageContract)
    {
        var itemResponse = GetCosmosContainer().CreateItemAsync(
            item: storageContract,
            partitionKey: new PartitionKey(storageContract.id)
        );

        return (await itemResponse).Resource;
    }

    public async Task DeleteTrainingById(string idToDelete)
    {
        await GetCosmosContainer().DeleteItemAsync<TrainingStorage>(
            id : idToDelete,
            partitionKey: new PartitionKey(idToDelete)
        );
    }

    public async Task<TrainingStorage> GetByIdAsync(string id)
    {
        var itemResponse = GetCosmosContainer().ReadItemAsync<TrainingStorage>(
            id: id,
            partitionKey: new PartitionKey(id)
        );

        return (await itemResponse).Resource;
    }

    public async Task<List<TrainingStorage>> GetPastTrainingsAsync()
    {
        var now = DateTime.UtcNow;

        var queryDefinition  = new QueryDefinition("SELECT * from c where c.Date < @now")
        .WithParameter("@now", now);

        var container = GetCosmosContainer();
        var iterator = container.GetItemQueryIterator<TrainingStorage>(queryDefinition);

        List<TrainingStorage> results = [];

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            results.AddRange(response.Resource);
        }

        return results;
    }

    public async Task<List<TrainingStorage>> GetUpcomingTrainingsAsync()
    {
        var now = DateTime.UtcNow;

        var queryDefinition  = new QueryDefinition("SELECT * from c where c.Date > @now")
        .WithParameter("@now", now);

        var container = GetCosmosContainer();
        var iterator = container.GetItemQueryIterator<TrainingStorage>(queryDefinition);

        List<TrainingStorage> results = [];

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            results.AddRange(response.Resource);
        }

        return results;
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
