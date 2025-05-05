using System;
using CoachApp.Training.Contracts;

namespace CoachApp.Training.Persistence;

public class TrainingCosmosRepository : ITrainingCosmosRepository
{
    public Task<TrainingResponse> CreateAsync(CreateTrainingRequest trainingRequest)
    {
        throw new NotImplementedException();
    }

    public Task<TrainingResponse> GetAsync(string id)
    {
        throw new NotImplementedException();
    }
}
