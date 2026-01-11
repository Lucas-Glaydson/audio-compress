namespace AudioProcessing.API.Services;

using Models;

public interface IAudioFileService
{
    Task<AudioMetadataModel> SaveAudioAsync(IFormFile file, string baseUrl);
    Task<IEnumerable<AudioFileDto>> GetAllAudioFilesAsync();
}
