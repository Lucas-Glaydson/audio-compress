namespace AudioProcessing.API.Services.Interfaces;

public interface ICloudStorageService
{
    Task<string> UploadAudioAsync(IFormFile file);
}