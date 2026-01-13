using AudioProcessing.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AudioProcessing.Infrastructure.Builders;

public static class AudioBuilder
{
    public static void BuildAudio(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AudioMetadataModel>(builder =>
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            
            builder.Property(e => e.Title).IsRequired().HasMaxLength(500);
            builder.Property(e => e.FileUrl).IsRequired().HasMaxLength(1000);
            builder.Property(e => e.DurationSeconds).IsRequired();
            builder.Property(e => e.Type).IsRequired().HasMaxLength(20);
            builder.Property(e => e.SizeMb).IsRequired();
            builder.Property(e => e.CreateAt).ValueGeneratedOnAdd();
        });
    }
}