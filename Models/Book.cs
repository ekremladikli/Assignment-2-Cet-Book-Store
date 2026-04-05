using System.ComponentModel.DataAnnotations;

namespace CetStudentBook.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kitap adı zorunludur.")]
    public string Name { get; set; }

    public string Author { get; set; }

    [Display(Name = "Yayın Tarihi")]
    public DateTime PublishDate { get; set; }

    [Display(Name = "Sayfa Sayısı")]
    [Range(1, 5000, ErrorMessage = "Sayfa sayısı 1 ile 5000 arasında olmalıdır.")] 
    public int PageCount { get; set; }

    [Display(Name = "Fiyat")]
    [Range(0.01, 100000, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")] 
    public decimal Price { get; set; }
    public bool IsSecondHand { get; set; }
    
    public int CategoryId { get; set; }
    
    public Category? Category { get; set; }
    
    public List<Comment> Comments { get; set; } = new();
}