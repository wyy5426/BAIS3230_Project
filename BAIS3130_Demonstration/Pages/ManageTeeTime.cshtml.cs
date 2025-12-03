using BAIS3130_Demonstration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace BAIS3130_Demonstration.Pages
{
    [Authorize]
    public class ManageTeeTimeModel : PageModel
    {
        [BindProperty]
        public int? CheckInIndex { get; set; }
        public List<TimeSlot> TimeSlots { get; set; } = new();
        [BindProperty]
        public List<ReservationEditModel> Reservations { get; set; } = new();

        [BindProperty]
        public int? UpdateIndex { get; set; }
        [BindProperty]
        public int? CancelIndex { get; set; }

        public void OnGet()
        {
            CBMS cbms = new();
            string email = User.Claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            int memberId = cbms.GetMemberIDByEmail(email);

            var allReservations = cbms.GetReservationsForMember(memberId);
            var futureReservations = allReservations
                .Where(r => r.Date >= DateTime.Today)
                .GroupBy(r => new { r.Date, r.MemberID }) // group by date
                .Select(g =>
                {
                    var group = g.OrderBy(r => r.TimeSlotID).ToList();
                    return new ReservationEditModel
                    {
                        ReservationID = group.First().ReservationID,
                        MemberID = group.First().MemberID,
                        Date = group.First().Date,
                        StartTimeSlotID = group.First().TimeSlotID,
                        EndTimeSlotID = group.Last().TimeSlotID,
                        NumberOfPlayers = group.First().NumberOfPlayers,
                        NumberOfCarts = group.First().NumberOfCarts ?? 0,
                        CheckIn = group.First().CheckIn
                    };
                }).ToList();

            Reservations = futureReservations;
            TimeSlots = cbms.GetTimeSlots();
        }

        public IActionResult OnPost()
        {
            CBMS cbms = new();
            TimeSlots = cbms.GetTimeSlots();

            if (UpdateIndex is not null && UpdateIndex >= 0 && UpdateIndex < Reservations.Count)
            {
                var item = Reservations[UpdateIndex.Value];
                cbms.UpdateReservationGroup(item);
            }

            if (CancelIndex is not null && CancelIndex >= 0 && CancelIndex < Reservations.Count)
            {
                var item = Reservations[CancelIndex.Value];
                cbms.CancelReservationGroup(item);
            }

            if (CheckInIndex is not null && CheckInIndex >= 0 && CheckInIndex < Reservations.Count)
            {
                var item = Reservations[CheckInIndex.Value];
                cbms.MarkReservationCheckedIn(item.MemberID, item.Date);
            }

            return RedirectToPage();
        }


        public class ReservationEditModel
        {
            public int ReservationID { get; set; }
            public DateTime Date { get; set; }
            public int StartTimeSlotID { get; set; }
            public int EndTimeSlotID { get; set; }
            public int NumberOfPlayers { get; set; }
            public int NumberOfCarts { get; set; }
            public int MemberID { get; set; }
            public bool CheckIn { get; set; }

        }
    }
}
