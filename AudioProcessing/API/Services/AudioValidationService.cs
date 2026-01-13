using AudioProcessing.API.Services.Interfaces;

namespace AudioProcessing.API.Services;

public class AudioValidationService : IAudioValidationService
{
    private static readonly string[] AllowedExtensions = [".mp3", ".wav"];

    public void Validate(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("File is empty", nameof(file));

        if (!file.ContentType.StartsWith("audio"))
            throw new ArgumentException("File type is not audio", nameof(file));

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
            throw new ArgumentException("File type is not mp3 or wav", nameof(file));
    }
}