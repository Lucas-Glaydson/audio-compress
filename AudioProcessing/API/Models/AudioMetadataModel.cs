using System.ComponentModel.DataAnnotations;

namespace AudioProcessing.API.Models;

public class AudioMetadataModel
{
    public Guid Id { get; set; } =  Guid.NewGuid();
    
    [MaxLength(500)]
    public string? Title { get; set; }
    
    public int? DurationSeconds { get; set; }
    
    public double? SizeMb { get; set; }
    
    [MaxLength(20)]
    public string? Type { get; set; }
    
    
    public DateTime? CreateAt { get; set; }
}