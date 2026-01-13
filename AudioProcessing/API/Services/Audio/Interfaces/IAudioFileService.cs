namespace AudioProcessing.API.Services.Audio.Interfaces;

using Models;

public interface IAudioFileService
{
    Task<AudioMetadataModel> SaveAudioAsync(IFormFile file);
    Task<IEnumerable<AudioMetadataModel>> GetAllAudioMetadataAsync(int pageNumber, int pageSize);
    Task<AudioMetadataModel> GetAudioMetadataAsyncById(Guid id);
}
