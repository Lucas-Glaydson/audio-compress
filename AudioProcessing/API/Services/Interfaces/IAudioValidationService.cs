namespace AudioProcessing.API.Services.Interfaces;

public interface IAudioValidationService
{
    void Validate(IFormFile file);
}