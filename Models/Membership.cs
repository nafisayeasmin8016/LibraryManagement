using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Membership
    {
        [Key]
        [Required]
        public Guid MemberId{ get; set; }
        [Required]
        public string MemberName { get; set; }
        [Required]
        public long MemberAadharNo { get; set; }
        public string MemberEmail { get; set; }
        [Required]
        public long MemberPhoneNo { get; set; }
        public DateOnly MemberDOB { get; set; }
        public string MemberAddress { get; set; }
        public DateOnly MemberDOJ { get; set; }
        public int MemberDueFine { get; set; }
    }
}
