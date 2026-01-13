using AudioProcessing.API.Services.Interfaces;
using NAudio.Wave;

namespace AudioProcessing.API.Services;

public class AudioDurationService : IAudioDurationService
{
    public async Task<int> GetDurationInSecondsAsync(IFormFile file)
    {
        var tempFilePath = Path.GetTempFileName();

        try
        {
            await using (var stream = new FileStream(tempFilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            await using var reader = new AudioFileReader(tempFilePath);
            return (int)reader.TotalTime.TotalSeconds;
        }
        finally
        {
            if (File.Exists(tempFilePath))
                File.Delete(tempFilePath);
        }
    }
}