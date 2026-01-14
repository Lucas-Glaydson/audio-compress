using FFMpegCore;
using FFMpegCore.Enums;
using FFMpegCore.Pipes;

namespace AudioProcessing.API.Services.Audio;

public class AudioCompressService
{
    public async Task<IFormFile> CompressToAac(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Invalid file.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext != ".mp3" && ext != ".wav")
            throw new ArgumentException("Just MP3 or WAV are supported.");

        using var inputStream = new MemoryStream();
        await file.CopyToAsync(inputStream);
        inputStream.Position = 0;

        var outputStream = new MemoryStream();

        await FFMpegArguments
            .FromPipeInput(new StreamPipeSource(inputStream))
            .OutputToPipe(new StreamPipeSink(outputStream), options => options
                .ForceFormat("adts") 
                .WithAudioCodec(AudioCodec.Aac)
                .WithAudioBitrate(128)
                .WithVariableBitrate(4))
            .ProcessAsynchronously();

        outputStream.Position = 0;

        var aacName = Path.GetFileNameWithoutExtension(file.FileName) + ".aac";
        return new FormFile(outputStream, 0, outputStream.Length, null!, aacName)
        {
            Headers = file.Headers,
            ContentType = "audio/aac",
        };
    }
}