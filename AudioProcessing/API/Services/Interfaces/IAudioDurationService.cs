namespace AudioProcessing.API.Services.Interfaces;

public interface IAudioDurationService
{
    Task<int> GetDurationInSecondsAsync(IFormFile file);
}