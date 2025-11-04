namespace catchupplatform2.News.Domain.Commands;

public record CreateFavoriteSourceCommand(string NewsApiKey, string SourceId);