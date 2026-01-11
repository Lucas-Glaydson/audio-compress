namespace AudioProcessing.API.Models;

public class AudioMetadataModel
{
    public string? Title { get; set; }
    public string? Artist { get; set; }
    public int? DurationSeconds { get; set; }
}