using AudioProcessing.API.Models;
using AudioProcessing.Infrastructure.Data;

namespace AudioProcessing.Infrastructure.Repository;

public class AudioMetadataRepository
{   
    private readonly AppDbContext _dbContext;
    
    public AudioMetadataRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<AudioMetadataModel> AddAsyncAudioMetadata(AudioMetadataModel audioMetadataModel)
    {
        _dbContext.AudioMetadatasModel.Add(audioMetadataModel);
        await _dbContext.SaveChangesAsync();

        return audioMetadataModel;
    }
}