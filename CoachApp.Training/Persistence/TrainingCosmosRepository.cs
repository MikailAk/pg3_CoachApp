using System;
using System.ComponentModel;
using CoachApp.Training.Contracts;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using Container = Microsoft.Azure.Cosmos.Container;

namespace CoachApp.Training.Persistence;

public class TrainingCosmosRepository(IOptions<TrainingCosmosOptions> options) : ITrainingCosmosRepository
{
    public async Task<TrainingStorage> CreateAsync(TrainingStorage storageContract)
    {
        TrainingResponse trainingResponse = new();
        var itemResponse = GetCosmosContainer().CreateItemAsync(
            item: storageContract,
            partitionKey: new PartitionKey(storageContract.Id)
        );

        return (await itemResponse).Resource;
    }

    public Task<TrainingResponse> GetAsync(string id)
    {
        throw new NotImplementedException();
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
