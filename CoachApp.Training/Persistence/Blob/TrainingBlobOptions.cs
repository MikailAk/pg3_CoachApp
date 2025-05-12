using System;

namespace CoachApp.Training.Persistence.Blob;

public class TrainingBlobOptions
{
    public string ConnectionString { get; set; }= string.Empty;
    public string ContainerName { get; set; }= string.Empty;
}
