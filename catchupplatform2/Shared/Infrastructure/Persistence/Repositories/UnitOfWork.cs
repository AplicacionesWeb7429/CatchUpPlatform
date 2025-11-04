using catchupplatform2.Shared.Infrastructure.Persistence.Configuration;
using catchupplatform2.Shared.Domain.Repositories;

namespace catchupplatform2.Shared.Infrastructure.Persistence.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task CompleteAsync()
    {
        await context.SaveChangesAsync();
    }
   
}