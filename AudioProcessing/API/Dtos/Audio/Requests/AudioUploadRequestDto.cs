namespace AudioProcessing.API.Dtos.Audio.Requests;

public class AudioUploadRequestDto
{
    public IFormFile File { get; set; }
    public string? Title { get; set; }
}