using System;

namespace CoachApp.Training.Contracts;

public class UploadTrainingVideoRequest
{
    public IFormFile Video { get; set; } = default!;
}
