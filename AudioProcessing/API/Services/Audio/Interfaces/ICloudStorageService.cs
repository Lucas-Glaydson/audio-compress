namespace AudioProcessing.API.Services.Audio.Interfaces;

public interface ICloudStorageService
{
    Task<string> UploadAudioAsync(IFormFile file);
}