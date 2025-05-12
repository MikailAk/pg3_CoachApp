using System;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Options;

namespace CoachApp.Training.Persistence.Blob;

public class TrainingBlobRepository(IOptions<TrainingBlobOptions> options) : ITrainingBlobRepository
{
    public async Task<Stream> ReadAsync(string blobName)
    {
        var blob = GetBlobClient(blobName + ".mp4");
        var content = await blob.DownloadStreamingAsync();
        return content.Value.Content;
    }

    public async Task WriteAsync(Stream content, string blobName){
        var blob = GetBlobClient(blobName + ".mp4");
        await blob.UploadAsync(content);
    }

    private BlobClient GetBlobClient(string fileName)
    {
        var client = new BlobServiceClient(options.Value.ConnectionString);
        var containerClient = client.GetBlobContainerClient(options.Value.ContainerName);
        return containerClient.GetBlobClient(fileName);
    }
}
