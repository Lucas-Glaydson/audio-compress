using AudioProcessing.API.Models;
using AudioProcessing.Infrastructure.Builders;
using Microsoft.EntityFrameworkCore;

namespace AudioProcessing.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AudioMetadataModel> AudioMetadatasModel { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.BuildAudio();
    }
}