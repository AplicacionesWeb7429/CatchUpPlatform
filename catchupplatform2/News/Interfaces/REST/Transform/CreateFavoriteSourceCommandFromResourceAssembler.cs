using catchupplatform2.News.Interfaces.REST.Resource;
using catchupplatform2.News.Domain.Commands;
namespace catchupplatform2.News.Interfaces.REST.Transform;

public static class CreateFavoriteSourceCommandFromResourceAssembler
{
    public static CreateFavoriteSourceCommand ToCommandFromResource(CreateFavoriteSourceResource resource)
    {
        return new CreateFavoriteSourceCommand(resource.NewsApiKey, resource.SourceId);
    }

}