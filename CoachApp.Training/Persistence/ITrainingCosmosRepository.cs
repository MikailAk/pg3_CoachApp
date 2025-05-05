using System;
using CoachApp.Training.Contracts;

namespace CoachApp.Training.Persistence;

public interface ITrainingCosmosRepository
{
Task<TrainingResponse> CreateAsync(CreateTrainingRequest trainingRequest);
Task<TrainingResponse> GetAsync(string id);
}
