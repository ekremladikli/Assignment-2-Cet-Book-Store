namespace CetStudentBook.Models;

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
}