using AudioProcessing.API.Models;

namespace AudioProcessing.API.Services;

public class AudioFileService : IAudioFileService
{
    public Task<AudioFileDto> SaveAudioAsync(IFormFile file, string baseUrl)
    {
        return Task.FromResult(new AudioFileDto(Guid.NewGuid(), file.FileName, baseUrl, new DateTime()));
    }

    public Task<IEnumerable<AudioFileDto>> GetAllAudioFilesAsync()
    {
        throw new NotImplementedException();
    }
}