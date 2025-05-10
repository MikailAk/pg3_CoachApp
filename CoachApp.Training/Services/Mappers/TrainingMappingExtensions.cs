using System;
using CoachApp.Training.Contracts;

namespace CoachApp.Training.Services.Mappers;

public static class TrainingMappingExtensions
{
    public static TrainingStorage MapToStorage(this CreateTrainingRequest request) {
        TrainingStorage trainingStorage = new TrainingStorage {
            Date = request.Date,
            Subject = request.Subject
        };

        return trainingStorage;
    }

    public static TrainingResponse MapToResponse(this TrainingStorage contract) {
        TrainingResponse trainingResponse = new() {
            Id = contract.id,
            Date = contract.Date,
            Location = contract.Location,
            Subject = contract.Subject
        };

        return trainingResponse;
    }
}
