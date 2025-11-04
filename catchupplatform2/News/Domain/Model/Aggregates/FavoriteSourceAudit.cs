using EntityFrameworkCore.CreatedUpdatedDate.Contracts;
using System.ComponentModel.DataAnnotations.Schema;

namespace catchupplatform2.News.Domain.Aggregates;

public partial class FavoriteSource : IEntityWithCreatedUpdatedDate
{
    [Column ("CreatedAt")] public DateTimeOffset? CreatedDate { get; set; }
    [Column ("UpdateAt")] public DateTimeOffset? UpdatedDate { get; set; }
}