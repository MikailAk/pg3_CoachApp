using System;

namespace CoachApp.Training.Contracts;

public class TrainingResponse
{
    public string Id { get; set; }
    public string Subject { get; set; }
    public DateTime Date { get; set; }
    public TrainingLocation Location { get; set; }
    public decimal RentalPrice { get; set; }
}