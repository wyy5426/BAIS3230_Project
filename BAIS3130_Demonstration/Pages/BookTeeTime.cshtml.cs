using BAIS3130_Demonstration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.IdentityModel.Tokens;
using System.Linq;
using System.Security.Claims;
using static System.Net.WebRequestMethods;

namespace BAIS3130_Demonstration.Pages
{
    [Authorize]
    public class BookTeeTimeModel : PageModel
    {
        private readonly IHttpContextAccessor _http;
        public BookTeeTimeModel(IHttpContextAccessor http)
        {
            _http = http;
        }
        public List<TimeSlot> TimeSlots { get; set; } = new List<TimeSlot>();
        public List<Reservation> DailyReservations { get; set; } = new List<Reservation>();

        [BindProperty(SupportsGet = true)]
        public DateTime SelectedDate { get; set; }

        [BindProperty]
        public string? message { get; set; }
        [BindProperty]
        public string? BookRow { get; set; } = null;

        // Dictionaries to hold computed data for display
        public Dictionary<int, string> TimeSlotMemberNames { get; set; } = new Dictionary<int, string>();
        public Dictionary<int, int> TimeSlotPlayersCount { get; set; } = new Dictionary<int, int>();
        public Dictionary<int, int> TimeSlotCartsCount { get; set; } = new Dictionary<int, int>();

        public void OnGet()
        {
            CBMS TeeTimeManagementSystem = new CBMS();
            TimeSlots = TeeTimeManagementSystem.GetTimeSlots();

            DailyReservations = TeeTimeManagementSystem.GetReservations(SelectedDate);

            ComputeDisplayData();
        }

        public void OnPost()
        {
            CBMS TeeTimeManagementSystem = new CBMS();
            TimeSlots = TeeTimeManagementSystem.GetTimeSlots();
            
            // Check if a Book button was clicked
            if (!BookRow.IsNullOrEmpty())
            {
                int rowIndex = int.Parse(Request.Form["BookRow"]);

                // Retrieve StartTime and EndTime from the selected row
                string clickedStartTime = Request.Form[$"RowStartTime_{rowIndex}"];
                string clickedEndTime = Request.Form[$"RowEndTime_{rowIndex}"];

                TimeSpan StartTime;
                TimeSpan EndTime;
                TimeSpan.TryParse(clickedStartTime, out StartTime);
                TimeSpan.TryParse(clickedEndTime, out EndTime);

                // Retrieve MemberID from claims
                string MemberEmail = User.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.Email)?.Value;
                int memberId = TeeTimeManagementSystem.GetMemberIDByEmail(MemberEmail);

                // Get TimeSlotIDs for start and end times
                int startSlotID = TeeTimeManagementSystem.GetTimeSlotID(StartTime);
                int endSlotID = TeeTimeManagementSystem.GetTimeSlotID(EndTime)+1;

                // Get all timeslot IDs between startSlotID and endSlotID (inclusive)
                List<int> timeSlotIDs = TimeSlots
                    .Where(slot => slot.TimeSlotID >= startSlotID && slot.TimeSlotID <= endSlotID)
                    .Select(slot => slot.TimeSlotID)
                    .ToList();

                List<Reservation> reservations = new List<Reservation>();

                // Create a Reservation for each TimeSlotID in the list
                // Read number of players and carts for the selected row
                int players = int.TryParse(Request.Form[$"RowPlayers_{rowIndex}"], out var p) ? p : 1;
                int carts = int.TryParse(Request.Form[$"RowCarts_{rowIndex}"], out var c) ? c : 1;

                foreach (int timeSlotID in timeSlotIDs)
                {
                    Reservation reservation = new Reservation
                    {
                        MemberID = memberId,
                        Date = SelectedDate,
                        TimeSlotID = timeSlotID,
                        NumberOfPlayers = players,
                        NumberOfCarts = carts
                    };
                    reservations.Add(reservation);
                }


                // Call BookTeeTime for each reservation
                foreach (var reservation in reservations)
                {
                    bool success = TeeTimeManagementSystem.BookTeeTime(reservation);
                    if (!success)
                    {
                        // Handle booking failure
                        message = "Failed to book some tee times.";
                    }
                    else
                    {
                        message = "Tee times booked successfully!";
                    }
                }
            }

            // After booking, retrieve current reservations for display
            DailyReservations = TeeTimeManagementSystem.GetReservations(SelectedDate);
            ComputeDisplayData();
        }

        private void ComputeDisplayData()
        {
            CBMS TeeTimeManagementSystem = new CBMS();
            TimeSlotMemberNames.Clear();
            TimeSlotPlayersCount.Clear();
            TimeSlotCartsCount.Clear();

            foreach (var slot in TimeSlots)
            {
                var slotReservations = DailyReservations
                    .Where(r => r.TimeSlotID == slot.TimeSlotID)
                    .ToList();

                if (slotReservations.Any())
                {
                    List<string> memberNames = new List<string>();
                    int totalPlayers = 0;
                    int totalCarts = 0;

                    foreach (var res in slotReservations)
                    {
                        string memberName = TeeTimeManagementSystem.GetMemberName(res.MemberID);
                        memberNames.Add(memberName);

                        totalPlayers += res.NumberOfPlayers;
                        totalCarts += res.NumberOfCarts ?? 0;
                    }

                    TimeSlotMemberNames[slot.TimeSlotID] = string.Join("<br/>", memberNames);
                    TimeSlotPlayersCount[slot.TimeSlotID] = totalPlayers;
                    TimeSlotCartsCount[slot.TimeSlotID] = totalCarts;
                }
                else
                {
                    TimeSlotMemberNames[slot.TimeSlotID] = string.Empty;
                    TimeSlotPlayersCount[slot.TimeSlotID] = 0;
                    TimeSlotCartsCount[slot.TimeSlotID] = 0;
                }
            }
        }
    }
}