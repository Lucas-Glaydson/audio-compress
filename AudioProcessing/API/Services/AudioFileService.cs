using AudioProcessing.API.Models;
using AudioProcessing.Infrastructure.Repository;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace AudioProcessing.API.Services;

public class AudioFileService : IAudioFileService
{
    private readonly AudioMetadataRepository _audioMetadataRepository;

    public AudioFileService(AudioMetadataRepository audioMetadataRepository)
    {
        _audioMetadataRepository = audioMetadataRepository;
    }

    public async Task<AudioMetadataModel> SaveAudioAsync(IFormFile file, Cloudinary cloudinary)
    {
        VerifyFile(file);

        var stream = file.OpenReadStream();
        
        var uploadParams = new VideoUploadParams()
        {
            File = new FileDescription(file.FileName, stream),
        };
        
        var audioUploaded = await cloudinary.UploadAsync(uploadParams);
        
        if (audioUploaded.StatusCode != System.Net.HttpStatusCode.OK)
            throw new InvalidOperationException($"Upload failed: {audioUploaded.Error?.Message}");
        
        var durationInSeconds = await GetAudioDurationInSeconds(file);
        
        var audioMetadata = new AudioMetadataModel
        {
            FileUrl = audioUploaded.SecureUrl.AbsoluteUri,
            Title = file.FileName,
            Type = file.ContentType,
            SizeMb = file.Length / (1024.0 * 1024.0),
            DurationSeconds = durationInSeconds,
            CreateAt = DateTime.UtcNow
        };

        await _audioMetadataRepository.AddAsyncAudioMetadata(audioMetadata);

        return audioMetadata;
    }
    
    private static void VerifyFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new Exception("File is empty");

        if (!file.ContentType.StartsWith("audio"))
            throw new Exception("File type is not audio");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        var allowedExtensions = new[] { ".mp3", ".wav" };

        if (!allowedExtensions.Contains(extension))
            throw new Exception("File type is not mp3 or wav");
    }

    private static async Task<int> GetAudioDurationInSeconds(IFormFile file)
    {
        int durationInSeconds;
        var tempFilePath = Path.GetTempFileName();
    
        try
        {
            await using (var stream = new FileStream(tempFilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
        
            await using var reader = new NAudio.Wave.AudioFileReader(tempFilePath);
            var seconds = reader.TotalTime.TotalSeconds;
            durationInSeconds = (int)seconds;
        }
        finally
        {
            if (File.Exists(tempFilePath))
            {
                File.Delete(tempFilePath);
            }
        }
        
        return durationInSeconds;
    }

    public Task<IEnumerable<AudioMetadataModel>> GetAllAudioMetadataAsync(int pageNumber, int pageSize)
    {
        return _audioMetadataRepository.GetAllAsyncAudioMetadata(pageNumber, pageSize);
    }
    
    public Task<AudioMetadataModel> GetAudioMetadataAsyncById(Guid id)
    {
        if(id == Guid.Empty) throw new ArgumentNullException(nameof(id));
        
        return _audioMetadataRepository.GetAudioMetadataAsyncById(id);
    }
}