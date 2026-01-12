using AudioProcessing.API.Models;
using AudioProcessing.Infrastructure.Repository;

namespace AudioProcessing.API.Services;

public class AudioFileService : IAudioFileService
{
    private readonly AudioMetadataRepository _audioMetadataRepository;

    public AudioFileService(AudioMetadataRepository audioMetadataRepository)
    {
        _audioMetadataRepository = audioMetadataRepository;
    }

    public async Task<AudioMetadataModel> SaveAudioAsync(IFormFile file, string baseUrl)
    {
        var sizeInBytes = file.Length;
        var sizeInMb = sizeInBytes / (1024.0 * 1024.0);
    
        int durationInSeconds;
        var tempFilePath = Path.GetTempFileName();
    
        try
        {
            // Salva o arquivo temporariamente
            await using (var stream = new FileStream(tempFilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
        
            // Lê duração com NAudio
            await using var reader = new NAudio.Wave.AudioFileReader(tempFilePath);
            var seconds = reader.TotalTime.TotalSeconds;
            durationInSeconds = (int)seconds;
        }
        finally
        {
            // Deleta o arquivo temporário
            if (File.Exists(tempFilePath))
            {
                File.Delete(tempFilePath);
            }
        }
    
        var audioMetadata = new AudioMetadataModel
        {
            Title = file.FileName,
            Type = file.ContentType,
            SizeMb = sizeInMb,
            DurationSeconds = durationInSeconds,
            CreateAt = DateTime.UtcNow
        };

        await _audioMetadataRepository.AddAsyncAudioMetadata(audioMetadata);

        return audioMetadata;
    }


    public Task<IEnumerable<AudioMetadataModel>> GetAllAudioMetadataAsync(int pageNumber, int pageSize)
    {
        return _audioMetadataRepository.GetAllAsyncAudioMetadata(pageNumber, pageSize);
    }
    
    public Task<AudioMetadataModel> GetAudioMetadataAsyncById(Guid id)
    {
        return _audioMetadataRepository.GetAudioMetadataAsyncById(id);
    }
}