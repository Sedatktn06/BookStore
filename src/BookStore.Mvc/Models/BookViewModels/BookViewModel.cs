namespace BookStore.Mvc.Models.BookViewModels;

public class BookViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Isbn { get; set; }
    public int PageCount { get; set; }
    public decimal Price { get; set; }
    public DateTime? PublishedDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
