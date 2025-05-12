using System;

namespace CoachApp.Training.Persistence;

public interface ITrainingBlobRepository
{
    Task<Stream> ReadAsync(string blobName);
    Task WriteAsync(Stream content, string blobName);
}
