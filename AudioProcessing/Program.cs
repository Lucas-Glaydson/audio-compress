using AudioProcessing.API.Config;
using AudioProcessing.API.Routes;
using AudioProcessing.API.Services.Audio;
using AudioProcessing.API.Services.Audio.Interfaces;
using AudioProcessing.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);



// Swagger config
builder.Services.AddOpenApi();
builder.ConfigSwagger();

// Cloudinary config
builder.ConfigCloudinary();

// Postgres Config
builder.ConfigPg();

builder.Services.AddScoped<AudioMetadataRepository>();
builder.Services.AddScoped<IAudioFileService, AudioFileService>();
builder.Services.AddScoped<IAudioValidationService, AudioValidationService>();
builder.Services.AddScoped<IAudioDurationService, AudioDurationService>();
builder.Services.AddScoped<ICloudStorageService, CloudinaryAudioStorageService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.MapOpenApi();
}
    
app.AudioRoutes();

app.UseHttpsRedirection();

app.Run();