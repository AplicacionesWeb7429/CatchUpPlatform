using catchupplatform2.News.Interfaces.REST.Resource;
using catchupplatform2.News.Domain.Aggregates;
namespace catchupplatform2.News.Interfaces.REST.Transform;

public static class FavoriteSourceResourceFromEntityAssembler
{
    public static FavoriteSourceResource ToResourceFromEntity(FavoriteSource entity)
    => new FavoriteSourceResource(entity.Id, entity.NewsApiKey, entity.SourceId);
}