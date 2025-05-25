using System;
using CoachApp.Training.Contracts;

namespace CoachApp.Training.Services;

public interface ITrainingService
{
    Task<TrainingResponse> CreateTrainingAsync(CreateTrainingRequest trainingRequest);
    Task<TrainingResponse?> GetTrainingByIdAsync(string id);
    Task<List<TrainingResponse>> GetUpcomingTrainingsAsync();
    Task<List<TrainingResponse>> GetPastTrainingsAsync();
    Task DeleteTrainingById(string id);
    Task<Stream?> GetTrainingVideoByIdAsync(string id);
    Task UploadTrainingVideoAsync(string trainingId, Stream content);
}
