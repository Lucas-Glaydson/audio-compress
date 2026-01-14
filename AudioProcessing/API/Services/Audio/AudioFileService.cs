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
    private readonly AudioCompressService _compressService;

    public AudioFileService(
        AudioMetadataRepository audioMetadataRepository,
        IAudioValidationService validationService,
        IAudioDurationService durationService,
        ICloudStorageService storageService, AudioCompressService compressService)
    {
        _audioMetadataRepository = audioMetadataRepository;
        _validationService = validationService;
        _durationService = durationService;
        _storageService = storageService;
        _compressService = compressService;
    }

    public async Task<AudioMetadataModel> SaveAudioAsync(IFormFile file)
    {
        _validationService.Validate(file);
        
        var compressedFile = await _compressService.CompressToAac(file);
        
        var fileUrl = await _storageService.UploadAudioAsync(compressedFile);
        var durationInSeconds = await _durationService.GetDurationInSecondsAsync(compressedFile);

        var audioMetadata = new AudioMetadataModel
        {
            FileUrl = fileUrl,
            Title = compressedFile.FileName,
            Type = compressedFile.ContentType,
            SizeMb = compressedFile.Length / (1024.0 * 1024.0),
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