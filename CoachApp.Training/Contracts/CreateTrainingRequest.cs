using System;

namespace CoachApp.Training.Contracts;

public class CreateTrainingRequest
{
    public string Subject { get; set; }
    public DateTime Date { get; set; }
    public TrainingLocation? Location { get; set; }
}
