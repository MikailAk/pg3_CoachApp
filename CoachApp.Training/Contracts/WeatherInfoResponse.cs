using System;

namespace CoachApp.Training.Contracts;

public class WeatherInfoResponse
{
    public string City { get; set; }
    public DateTime Timestamp { get; set; }
    public string Condition { get; set; } // e.g., "Rain"
    public double TemperatureCelsius { get; set; }
}
