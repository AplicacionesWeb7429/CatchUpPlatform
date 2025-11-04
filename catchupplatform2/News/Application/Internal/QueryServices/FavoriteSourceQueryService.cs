using System.Reflection.Metadata;
using catchupplatform2.News.Domain.Repositories;
using catchupplatform2.News.Domain.Services;
using catchupplatform2.Shared.Domain.Repositories;
using catchupplatform2.News.Domain.Aggregates;
using catchupplatform2.News.Domain.Commands;
using catchupplatform2.News.Domain.Queries;
using catchupplatform2.News.Domain.Services;

namespace catchupplatform2.News.Application.Internal.QueryServices;

public class FavoriteSourceQueryService(IFavoriteSourceRepository favoriteSourceRepository, IUnitOfWork unitOfWork) 
    : IFavoriteSourceQueryService
{
    public async Task <IEnumerable<FavoriteSource>> Handle(GetAllFavoriteSourceByNewsApiKeyQuery query)
    {
        return await favoriteSourceRepository.FindByNewsApiKeyAsync(query.NewsApiKey);
    }

    public async Task<FavoriteSource?> Handle(GetFavoriteSourceByNewsApiKeyAndSourceIdQuery query)
    { 
        return await favoriteSourceRepository.FindByNewsApiKeyAndSourceIdAsync(query.NewsApiKey, query.SourceId); 
    }

    public async Task<FavoriteSource?> Handle(GetFavoriteSourceByIdQuery query)
    {
        return await favoriteSourceRepository.FindByIdAsync(query.Id);
    }
}