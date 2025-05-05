using System;

namespace CoachApp.Training.Contracts;

public class TrainingStorage
{
    public string Id { get; set; } = string.Empty;
    public string Subject = string.Empty;
    public DateTime Date { get; set; }
    public TrainingLocation Location { get; set; }
    public decimal RentalPrice {get;set;}
}
