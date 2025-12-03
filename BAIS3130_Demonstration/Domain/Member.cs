using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BAIS3130_Demonstration.Domain
{
    public class Member
    {
        [Key]
        public int MemberID { get; set; }

        [Required]
        [MaxLength(50)] // Adjust the maximum length as per the database requirement
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)] // Adjust the maximum length as per the database requirement
        public string LastName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)] // Adjust the maximum length as per the database requirement
        public string MembershipType { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)] // Adjust the maximum length as per the database requirement
        public string MembershipStatus { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(15)] // Adjust the maximum length as per the database requirement
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(100)] // Adjust the maximum length as per the database requirement
        public string Email { get; set; } = string.Empty;

        [MaxLength(100)] // Adjust the maximum length as per the database requirement
        public string Address { get; set; } = string.Empty;
        public int? Sponsor1ID { get; set; } = null;
        public int? Sponsor2ID { get; set; } = null;

    }
}
