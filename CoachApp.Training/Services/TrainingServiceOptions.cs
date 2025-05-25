using System;

namespace CoachApp.Training.Services;

public class TrainingServiceOptions
{
    public string WeatherApiKey { get; set; } = string.Empty;
    public string PlayerServiceLink {get;set;} = string.Empty;
}
