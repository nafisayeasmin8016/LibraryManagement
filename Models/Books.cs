using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Books
    {
        [Required]
        [Key]
        public Guid BookId { get; set; }
        [Required]
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
        public string BookCategory { get; set; }
        public int TotalCopy { get; set; }
        public int AvailableCopies { get; set; }

    }
}
