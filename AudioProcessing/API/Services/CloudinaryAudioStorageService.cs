using AudioProcessing.API.Services.Interfaces;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using System.Net;

namespace AudioProcessing.API.Services;

public class CloudinaryAudioStorageService : ICloudStorageService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryAudioStorageService(Cloudinary cloudinary)
    {
        _cloudinary = cloudinary;
    }

    public async Task<string> UploadAudioAsync(IFormFile file)
    {
        await using var stream = file.OpenReadStream();

        var uploadParams = new VideoUploadParams
        {
            File = new FileDescription(file.FileName, stream)
        };

        var audioUploaded = await _cloudinary.UploadAsync(uploadParams);

        if (audioUploaded.StatusCode != HttpStatusCode.OK)
            throw new InvalidOperationException($"Upload failed: {audioUploaded.Error?.Message}");

        return audioUploaded.SecureUrl.AbsoluteUri;
    }
}