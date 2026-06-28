using BookStore.Core.Entities;

namespace BookStore.Entities.Concrete
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<BookCategory> BookCategories { get; set; } = [];
    }
}
