using BookStore.Core.DataAccess;
using BookStore.Entities.Concrete;

namespace BookStore.DataAccess.Abstract;

public interface IBookDal:IRepository<Book>
{
}
