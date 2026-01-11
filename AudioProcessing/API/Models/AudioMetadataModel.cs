using System.ComponentModel.DataAnnotations;

namespace AudioProcessing.API.Models;

public class AudioMetadataModel
{
    public Guid Id { get; set; } =  Guid.NewGuid();
    
    [MaxLength(500)]
    public string? Title { get; set; }
    
    public int? DurationSeconds { get; set; }
    
    [MaxLength(4)]
    public string? Type { get; set; }
    
    public DateTime? CreateAt { get; set; } = new DateTime();
}