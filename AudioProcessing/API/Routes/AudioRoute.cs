using AudioProcessing.API.Services;

namespace AudioProcessing.API.Routes;

public static class AudioRoute
{
    public static void AudioRoutes(this WebApplication app)
    {
        var route = app.MapGroup("audio").WithTags("audio");
        route.MapGet("/", () => "Audio route started");
    
        route.MapPost("/", async (IAudioFileService audioFileService, IFormFile audioFile, string audioUrl) => 
            await audioFileService.SaveAudioAsync(audioFile, audioUrl))
            .DisableAntiforgery();
    }

}