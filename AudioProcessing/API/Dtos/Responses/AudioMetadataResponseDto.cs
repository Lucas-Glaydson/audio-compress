namespace AudioProcessing.API.Dtos.Responses;

public class AudioMetadataResponseDto
{
    public Guid Id { get; set; }
    public string FileUrl { get; set; }
    public string Title { get; set; }
    public string Type { get; set; }
    public double SizeMb { get; set; }
    public int DurationSeconds { get; set; }
    public DateTime CreatedAt { get; set; }
}