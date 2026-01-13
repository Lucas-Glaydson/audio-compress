namespace AudioProcessing.API.Services.Audio.Interfaces;

public interface IAudioValidationService
{
    void Validate(IFormFile file);
}