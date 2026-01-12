namespace AudioProcessing.API.Services;

using Models;

public interface IAudioFileService
{
    Task<AudioMetadataModel> SaveAudioAsync(IFormFile file, string baseUrl);
    Task<IEnumerable<AudioMetadataModel>> GetAllAudioMetadataAsync(int pageNumber, int pageSize);
    Task<AudioMetadataModel> GetAudioMetadataAsyncById(Guid id);
}
