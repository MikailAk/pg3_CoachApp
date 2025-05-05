using System;

namespace CoachApp.Training.Contracts;

public class CreateTrainingRequest
{ 
    public string Subject { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TrainingLocation? Location { get; set; }

   
}
