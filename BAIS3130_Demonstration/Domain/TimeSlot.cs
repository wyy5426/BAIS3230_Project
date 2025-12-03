using System.ComponentModel.DataAnnotations;

namespace BAIS3130_Demonstration.Domain
{
    public class TimeSlot
    {
        [Key]
        public int TimeSlotID { get; set; }

        [Required]
        public TimeSpan Time { get; set; }
    }
}
