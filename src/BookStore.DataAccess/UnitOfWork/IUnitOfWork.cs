using BookStore.DataAccess.Abstract;

namespace BookStore.DataAccess.UnitOfWork;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
