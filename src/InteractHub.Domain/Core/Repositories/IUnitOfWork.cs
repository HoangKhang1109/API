using InteractHub.Domain.Core.Models;

namespace InteractHub.Domain.Core.Repositories
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();
        Task RollBackChangesAsync();
        Task ExecuteInTransactionAsync(Func<Task> action);
        IBaseRepositoryAsync<T> Repository<T>() where T : BaseEntity;
    }
}
