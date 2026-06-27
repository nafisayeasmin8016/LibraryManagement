using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    public class IssueBooks
    {
        public Guid IssueId { get; set; }

        public Books BookId { get; set; }

        public Membership MemberId { get; set; }

        public DateOnly IssueDate { get; set; }

        public DateOnly? ReturnDate { get; set; }

        public int LateFine { get; set; }
    }
}
