using System;

namespace CoachApp.Training.Contracts;

public class CreateTrainingRequest
{
    public string Subject { get; set; } = string.Empty;
    public DateTime Date { get; set; }
 
    public CreateTrainingRequest(string subject, DateTime date)
    {
        if (string.IsNullOrWhiteSpace(subject) || subject.Length < 3)
            throw new ArgumentException("Subject must be at least 3 characters long.", nameof(subject));

        if (date.Date < DateTime.Today)
            throw new ArgumentException("Training date cannot be in the past.", nameof(date));

        Subject = subject;
        Date = date;
    }   
}
