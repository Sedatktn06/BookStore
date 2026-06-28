using BookStore.DataAccess.Abstract;
using BookStore.DataAccess.Concrete.Contexts;
using BookStore.Entities.Concrete;

namespace BookStore.DataAccess.Concrete.EntityFramework.Repositories;

public sealed class EfBookDal:EfRepositoryBase<Book>, IBookDal
{
    public EfBookDal(BookStoreDbContext context) : base(context)
    {
        
    }
}
