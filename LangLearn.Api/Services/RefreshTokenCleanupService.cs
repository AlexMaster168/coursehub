using LangLearn.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace LangLearn.Api.Services;

public class RefreshTokenCleanupService : BackgroundService
{
    private readonly IServiceProvider _services;

    public RefreshTokenCleanupService(IServiceProvider services)
    {
        _services = services;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var expired = await db.RefreshTokens
                .Where(rt => rt.ExpiresAt < DateTime.UtcNow || rt.IsRevoked)
                .ToListAsync(stoppingToken);

            if (expired.Count > 0)
            {
                db.RefreshTokens.RemoveRange(expired);
                await db.SaveChangesAsync(stoppingToken);
            }

            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }
}
