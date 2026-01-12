using AudioProcessing.API.Models;
using AudioProcessing.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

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

    public async Task<IEnumerable<AudioMetadataModel>> GetAllAsyncAudioMetadata(int pageNumber, int pageSize)
    {
        return await _dbContext.AudioMetadatasModel
            .OrderBy(audioMetadataModel => audioMetadataModel.CreateAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<AudioMetadataModel> GetAudioMetadataAsyncById(Guid id)
    {
        var audio = await  _dbContext.AudioMetadatasModel.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        
        return audio ?? throw new KeyNotFoundException("Audio metadata not found");
    }
}