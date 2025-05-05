using System;
using CoachApp.Training.Contracts;

namespace CoachApp.Training.Services;

public interface ITrainingService
{
    Task<TrainingResponse> CreateTrainingAsync(CreateTrainingRequest trainingRequest);
    Task<TrainingResponse?> GetTrainingAsync(string id);
}
