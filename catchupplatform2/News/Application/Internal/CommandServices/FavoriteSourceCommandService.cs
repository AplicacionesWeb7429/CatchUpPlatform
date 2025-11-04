using catchupplatform2.News.Domain.Aggregates;
using catchupplatform2.News.Domain.Commands;
using catchupplatform2.News.Domain.Repositories;
using catchupplatform2.Shared.Domain.Repositories;
using catchupplatform2.News.Domain.Services;

namespace catchupplatform2.News.Application.Internal.CommandServices;

public class FavoriteSourceCommandService(IFavoriteSourceRepository favoriteSourceRepository,
    IUnitOfWork unitOfWork) : IFavoriteSourceCommandService
{

    public async Task<FavoriteSource?> Handle(CreateFavoriteSourceCommand command)
    {
        var favoriteSource = await favoriteSourceRepository.FindByNewsApiKeyAndSourceIdAsync(command.NewsApiKey, command.SourceId);
        
        if (favoriteSource != null)
            throw new ArgumentException($"Favorite source with key {command.NewsApiKey} already exists");

        favoriteSource = new FavoriteSource(command);

        try
        {
            await favoriteSourceRepository.AddAsync(favoriteSource);
            await unitOfWork.CompleteAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        return favoriteSource;
    }
}