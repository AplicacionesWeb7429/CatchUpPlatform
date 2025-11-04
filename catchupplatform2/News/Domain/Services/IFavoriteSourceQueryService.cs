using catchupplatform2.News.Domain.Aggregates;
using catchupplatform2.News.Domain.Queries;

namespace catchupplatform2.News.Domain.Services;

public interface IFavoriteSourceQueryService
{
    Task<FavoriteSource?> Handle(GetFavoriteSourceByNewsApiKeyAndSourceIdQuery query);
    
    Task<FavoriteSource?> Handle(GetFavoriteSourceByIdQuery query);
    
    Task<IEnumerable<FavoriteSource>> Handle(GetAllFavoriteSourceByNewsApiKeyQuery query);
    
}