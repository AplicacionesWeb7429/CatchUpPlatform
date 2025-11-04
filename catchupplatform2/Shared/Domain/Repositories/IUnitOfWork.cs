namespace catchupplatform2.Shared.Domain.Repositories;

public interface IUnitOfWork
{
    Task CompleteAsync();
}