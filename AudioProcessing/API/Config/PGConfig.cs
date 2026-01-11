using AudioProcessing.Infrastructure.Data;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;

namespace AudioProcessing.API.Config;

public static class PgConfig
{
    public static void ConfigPg(this WebApplicationBuilder builder)
    {
        Env.TraversePath().Load();

        var pgUrl = Environment.GetEnvironmentVariable("DATABASE_URL") ?? 
                    throw new InvalidOperationException("Postgres: host não encontrado.");
        
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(pgUrl));

    }
}