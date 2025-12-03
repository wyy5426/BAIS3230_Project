using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BAIS3130_Demonstration.Domain
{
    public class StandingTeeTimeRequest
    {
        public int MemberID { get; set; }
        public string ShareHolderName { get; set; } = string.Empty;
        public string? RequestedDayOfWeek { get; set; }
        public TimeSpan RequestedTeeTime { get; set; }
        public DateTime RequestedStartDate { get; set; }
        public DateTime RequestedEndDate { get; set; }
        public int? MemberNumber1 { get; set; }
        public string? MemberName1 { get; set; }
        public int? MemberNumber2 { get; set; }
        public string? MemberName2 { get; set; }
        public int? MemberNumber3 { get; set; }
        public string? MemberName3 { get; set; }
        public int? PriorityNumber { get; set; }
        public TimeSpan? ApprovedTeeTime { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }
}
