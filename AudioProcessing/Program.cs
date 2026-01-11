using AudioProcessing.API.Config;
using AudioProcessing.API.Routes;
using AudioProcessing.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.ConfigSwagger();

builder.ConfigCloudnary();

builder.Services.AddScoped<IAudioFileService, AudioFileService>();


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