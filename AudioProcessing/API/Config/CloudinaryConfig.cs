using CloudinaryDotNet;
using DotNetEnv;

namespace AudioProcessing.API.Config;

public static class CloudinaryConfig
{
    public static void ConfigCloudinary(this WebApplicationBuilder builder)
    {
        Env.TraversePath().Load();

        var cloudName = Environment.GetEnvironmentVariable("CLOUDINARY_CLOUD_NAME") ?? 
                        throw new InvalidOperationException("Cloudinary cloud_name não encontrado.");
        
        var apiKey = Environment.GetEnvironmentVariable("CLOUDINARY_API_KEY") ?? 
                     throw new InvalidOperationException("Cloudinary api_key não encontrado.");
        
        var apiSecret = Environment.GetEnvironmentVariable("CLOUDINARY_API_SECRET") ?? 
                        throw new InvalidOperationException("Cloudinary api_secret não encontrado.");

        var cloudinary = new Cloudinary(new Account(cloudName, apiKey, apiSecret));

        builder.Services.AddSingleton(cloudinary);
    }
}