using AudioProcessing.API.Models;
using AudioProcessing.API.Services.Audio.Interfaces;
using AudioProcessing.Infrastructure.Repository;

namespace AudioProcessing.API.Services.Audio;

public class AudioFileService : IAudioFileService
{
    private readonly AudioMetadataRepository _audioMetadataRepository;
    private readonly IAudioValidationService _validationService;
    private readonly IAudioDurationService _durationService;
    private readonly ICloudStorageService _storageService;

    public AudioFileService(
        AudioMetadataRepository audioMetadataRepository,
        IAudioValidationService validationService,
        IAudioDurationService durationService,
        ICloudStorageService storageService)
    {
        _audioMetadataRepository = audioMetadataRepository;
        _validationService = validationService;
        _durationService = durationService;
        _storageService = storageService;
    }

    public async Task<AudioMetadataModel> SaveAudioAsync(IFormFile file)
    {
        _validationService.Validate(file);

        var fileUrl = await _storageService.UploadAudioAsync(file);
        var durationInSeconds = await _durationService.GetDurationInSecondsAsync(file);

        var audioMetadata = new AudioMetadataModel
        {
            FileUrl = fileUrl,
            Title = file.FileName,
            Type = file.ContentType,
            SizeMb = file.Length / (1024.0 * 1024.0),
            DurationSeconds = durationInSeconds,
            CreateAt = DateTime.UtcNow
        };

        await _audioMetadataRepository.AddAsyncAudioMetadata(audioMetadata);
        
        return  audioMetadata;
    }

    public Task<IEnumerable<AudioMetadataModel>> GetAllAudioMetadataAsync(int pageNumber, int pageSize)
    {
        return _audioMetadataRepository.GetAllAsyncAudioMetadata(pageNumber, pageSize);
    }

    public Task<AudioMetadataModel> GetAudioMetadataAsyncById(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentNullException(nameof(id));

        return _audioMetadataRepository.GetAudioMetadataAsyncById(id);
    }
}