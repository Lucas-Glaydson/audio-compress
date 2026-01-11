using Microsoft.OpenApi;

namespace AudioProcessing.API.Config;

public static class SwaggerConfig
{
    public static void ConfigSwagger(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();
    
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Audio Processing",
                Version = "v1",
                Description = "This project is responsible for managing audio files."
            });
        });
    }
}
