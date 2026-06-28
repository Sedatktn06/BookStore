using BookStore.Core.Entities;

namespace BookStore.Entities.Concrete;

public class Book:BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Isbn { get; set; }
    public int PageCount { get; set; }
    public decimal Price { get; set; }
    public DateTime? PublishedDate { get; set; }
    public ICollection<BookCategory> BookCategories { get; set; } = [];
}
