using BookStore.DataAccess.Concrete.Contexts;

namespace BookStore.DataAccess.UnitOfWork;

public class EfUnitOfWork : IUnitOfWork
{
    private readonly BookStoreDbContext _dbContext;

    public EfUnitOfWork(BookStoreDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
