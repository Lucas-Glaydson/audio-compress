namespace AudioProcessing.API.Services.Audio.Interfaces;

public interface IAudioDurationService
{
    Task<int> GetDurationInSecondsAsync(IFormFile file);
}