using Microsoft.EntityFrameworkCore;
using catchupplatform2.News.Domain.Aggregates;
using catchupplatform2.News.Domain.Repositories;
using catchupplatform2.Shared.Infrastructure.Persistence.Configuration;
using catchupplatform2.Shared.Domain.Repositories;
using catchupplatform2.Shared.Infrastructure.Persistence.Repositories;

namespace catchupplatform2.News.Infrastructure.Repositories;

public class FavoriteSourceRepository(AppDbContext context) : BaseRepository<FavoriteSource>(context), IFavoriteSourceRepository
{
    public async Task<IEnumerable<FavoriteSource>> FindByNewsApiKeyAsync(string newsApiKey)
    {
        return await Context.Set<FavoriteSource>().Where(f => f.NewsApiKey == newsApiKey).ToListAsync();
    }
    
    public async Task<FavoriteSource?> FindByNewsApiKeyAndSourceIdAsync(string newsApiKey, string sourceId)
    {
        return await Context.Set<FavoriteSource>()
            .FirstOrDefaultAsync(f => f.NewsApiKey == newsApiKey && f.SourceId == sourceId);
    }
}