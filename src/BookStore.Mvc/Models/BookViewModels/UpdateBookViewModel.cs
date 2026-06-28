using System.ComponentModel.DataAnnotations;

namespace BookStore.Mvc.Models.BookViewModels;

public class UpdateBookViewModel
{
    [Required(ErrorMessage = "Kitap Id'si zorunludur!")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Kitap adı zorunludur!")]
    [MaxLength(200, ErrorMessage = "Kitap adı en fazla 200 karakter olabilir!")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yazar adı zorunludur!")]
    [MaxLength(150, ErrorMessage = "Yazar adı en fazla 150 karakter olabilir!")]
    public string AuthorName { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir!")]
    public string? Description { get; set; }

    [MaxLength(20, ErrorMessage = "ISBN en fazla 20 karakter olabilir!")]
    public string? Isbn { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Sayfa sayısı 1'den büyük olmalıdır!")]
    public int PageCount { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır!")]
    public decimal Price { get; set; }

    public DateTime? PublishedDate { get; set; }
}
