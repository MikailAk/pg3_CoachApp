using System;

namespace CoachApp.Training.Persistence;

public class TrainingCosmosOptions
{
    public string ConnectionString { get; set; }= string.Empty;
    public string DatabaseName { get; set; }= string.Empty;
    public string ContainerName { get; set; }= string.Empty;
}
