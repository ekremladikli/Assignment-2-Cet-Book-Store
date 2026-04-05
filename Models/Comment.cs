namespace CetStudentBook.Models;
public class Comment {
    public int Id { get; set; }
    public string Content { get; set; }
    public string UserName { get; set; }
    public int BookId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
}