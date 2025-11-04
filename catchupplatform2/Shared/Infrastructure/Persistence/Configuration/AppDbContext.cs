using catchupplatform2.News.Domain.Aggregates;
using catchupplatform2.Shared.Infrastructure.Persistence.Configuration.Extensions;
using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;

namespace catchupplatform2.Shared.Infrastructure.Persistence.Configuration;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(builder);
    }

    protected override void OnModelCreating(ModelBuilder Builder)
    {
        base.OnModelCreating(Builder);

        Builder.Entity<FavoriteSource>().HasKey(f => f.Id);
        Builder.Entity<FavoriteSource>().Property(f => f.Id).IsRequired().ValueGeneratedOnAdd();
        Builder.Entity<FavoriteSource>().Property(f=> f.SourceId).IsRequired();
        Builder.Entity<FavoriteSource>().Property(f=> f.NewsApiKey).IsRequired();
        
        Builder.UseSnakeCaseNamingConvention();
    }
}