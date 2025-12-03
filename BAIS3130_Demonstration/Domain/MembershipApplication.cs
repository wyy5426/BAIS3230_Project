namespace BAIS3130_Demonstration.Domain
{
    public class MembershipApplication
    {
        public int ApplicationID { get; set; }

        // Applicant Info
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public string Occupation { get; set; }

        // Membership Type
        public string ApplicationType { get; set; } // Shareholder or Associate

        // Sponsors
        public string Sponsor1Name { get; set; }
        public DateTime Sponsor1SignatureDate { get; set; }
        public string Sponsor2Name { get; set; }
        public DateTime Sponsor2SignatureDate { get; set; }

        // Status Tracking
        public string Status { get; set; } = "Pending"; // Default to Pending
        public string StatusComment { get; set; }
        public bool Approved { get; set; } = false;     // Default to false

        public string ApprovedBy { get; set; }

        public DateTime ApplicationDate { get; set; } = DateTime.Now;
    }
}
