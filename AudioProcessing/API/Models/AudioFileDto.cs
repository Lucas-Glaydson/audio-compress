namespace AudioProcessing.API.Models;

public record AudioFileDto(Guid Id, string FileName, string Url, DateTime CreatedAt);
