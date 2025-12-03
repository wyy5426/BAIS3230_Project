using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BAIS3130_Demonstration.Domain
{
    public class Reservation
    {
        public int ReservationID { get; set; }
        public int MemberID { get; set; }
        public DateTime Date { get; set; }
        public int TimeSlotID { get; set; }
        public int NumberOfPlayers { get; set; }
        public int? NumberOfCarts { get; set; }
        public TimeSlot? TimeSlot { get; set; }
        public bool CheckIn { get; set; } // <-- new

    }
}
