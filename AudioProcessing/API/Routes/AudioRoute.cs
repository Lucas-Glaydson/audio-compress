using AudioProcessing.API.Services.Audio.Interfaces;
using CloudinaryDotNet;

namespace AudioProcessing.API.Routes;

public static class AudioRoute
{
    public static void AudioRoutes(this WebApplication app)
    {
        var route = app.MapGroup("audio").WithTags("audio");
    
        route.MapPost("/", async (IAudioFileService audioFileService, IFormFile audioFile) => 
                await audioFileService.SaveAudioAsync(audioFile))
            .DisableAntiforgery();

        route.MapGet("/",
            async (IAudioFileService audioFileService, int? pageNumber, int? pageSize) =>
            {
                var page = pageNumber is null or <= 0 ? 1 : pageNumber.Value;
                var size = pageSize is null or <= 0 ? 10 : pageSize.Value;

                return await audioFileService.GetAllAudioMetadataAsync(page, size);
            });

        route.MapGet("/{id:guid}",
            async (Guid id, IAudioFileService audioFileService) =>
            {
                if(id == Guid.Empty) return Results.BadRequest();
                
                return Results.Ok(await audioFileService.GetAudioMetadataAsyncById(id));
            });
    }
}