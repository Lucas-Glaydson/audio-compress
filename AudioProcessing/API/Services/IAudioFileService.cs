namespace AudioProcessing.API.Services;

using Models;

public interface IAudioFileService
{
    Task<AudioFileDto> SaveAudioAsync(IFormFile file, string baseUrl);
    Task<IEnumerable<AudioFileDto>> GetAllAudioFilesAsync();
}
