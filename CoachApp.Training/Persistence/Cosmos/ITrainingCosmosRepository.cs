using System;
using CoachApp.Training.Contracts;

namespace CoachApp.Training.Persistence;

public interface ITrainingCosmosRepository
{
Task<TrainingStorage> CreateAsync(TrainingStorage storageContract);
Task<TrainingStorage> GetByIdAsync(string id);
    Task<List<TrainingStorage>> GetUpcomingTrainingsAsync();
Task<List<TrainingStorage>> GetPastTrainingsAsync();
Task DeleteTrainingById(string id);
Task<bool> CheckIfTrainingExistsAsync(DateTime date);
}
