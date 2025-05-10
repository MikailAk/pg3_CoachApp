using System;
using System.Text.Json.Serialization;

namespace CoachApp.Training.Contracts;

public class TrainingStorage
{
    public string id { get; set; } = string.Empty;
    public string Subject = string.Empty;
    public DateTime Date { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TrainingLocation Location { get; set; }
}
