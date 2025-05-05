using System;
using CoachApp.Training.Contracts;

namespace CoachApp.Training.Persistence;

public interface ITrainingCosmosRepository
{
Task<TrainingStorage> CreateAsync(TrainingStorage storageContract);
Task<TrainingResponse> GetAsync(string id);
}
