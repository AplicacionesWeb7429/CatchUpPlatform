using catchupplatform2.News.Domain.Aggregates;
using catchupplatform2.News.Domain.Commands;
namespace catchupplatform2.News.Domain.Services;

public interface IFavoriteSourceCommandService
{
    Task<FavoriteSource?> Handle(CreateFavoriteSourceCommand command);
}