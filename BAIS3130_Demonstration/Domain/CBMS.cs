using BAIS3130_Demonstration.Pages;
using BAIS3130_Demonstration.TechnicalServices;

namespace BAIS3130_Demonstration.Domain
{

    public class CBMS
    {

        public void MarkReservationCheckedIn(int memberID, DateTime date)
        {
            Reservations manager = new();
            manager.MarkCheckedIn(memberID, date);
        }

        public List<Reservation> GetReservationsForMember(int memberID)
        {
            Reservations manager = new();
            return manager.GetReservationsByMemberID(memberID);
        }
        public void UpdateReservationGroup(ManageTeeTimeModel.ReservationEditModel model)
        {
            Reservations manager = new();
            manager.UpdateReservationGroup(model);
        }

        public void CancelReservationGroup(ManageTeeTimeModel.ReservationEditModel model)
        {
            Reservations manager = new();
            manager.CancelReservationGroup(model);
        }


        public List<PlayerScore> GetScoresByMemberID(int memberID)
        {
            PlayerScores manager = new();
            return manager.GetScoresByMemberID(memberID);
        }


        public int? GetMemberIDByName(string firstName, string lastName)
        {
            Members manager = new();
            return manager.GetMemberIDByName(firstName, lastName);
        }


        public bool AddNewMember(Member member)
        {
            Members manager = new();
            return manager.InsertMember(member);
        }

        public StandingTeeTimeRequest? GetStandingTeeTimeRequestByMemberID(int memberID)
        {
            StandingTeeTimeRequests manager = new();
            return manager.GetStandingTeeTimeRequestByMemberID(memberID);
        }


        public bool CancelStandingTeeTimeRequest(int memberID)
        {
            StandingTeeTimeRequests manager = new();
            manager.CancelStandingTeeTimeRequest(memberID);
            return true;
        }

        public List<MembershipApplication> GetMembershipApplicationsForReview()
        {
            MembershipApplications applicationManager = new();
            return applicationManager.GetMembershipApplicationsForReview();
        }

        public MembershipApplication GetMembershipApplicationByID(int applicationID)
        {
            MembershipApplications manager = new();
            return manager.GetMembershipApplicationByID(applicationID);
        }

        public bool UpdateMembershipApplicationReview(MembershipApplication application)
        {
            bool result = false;

            MembershipApplications applicationManager = new();
            applicationManager.UpdateMembershipApplicationReview(application);
            result = true;

            return result;
        }
        public bool RecordMembershipApplication(MembershipApplication application)
        {
            bool result = false;

            MembershipApplications ApplicationManager = new();

            ApplicationManager.RecordMembershipApplication(application);
            result = true;

            return result;
        }

        public bool RecordPlayerScore(PlayerScore score)
        {
            bool result = false;

            PlayerScores ScoreManager = new();

            ScoreManager.RecordPlayerScore(score);
            result = true;

            return result;
        }

        public bool RequestStandingTeeTime(StandingTeeTimeRequest request)
        {
            bool result = false;

            StandingTeeTimeRequests RequestManager = new();

            result = RequestManager.RequestStandingTeeTime(request);

            return result;
        }

        public bool BookTeeTime(Reservation request)
        {
            bool result = false;

            Reservations RequestManager = new();

            result = RequestManager.BookTeeTime(request);

            return result;
        }

        public List<TimeSlot> GetTimeSlots()
        {
            List<TimeSlot> result = new();

            Reservations RequestManager = new();

            result = RequestManager.GetTimeSlots();

            return result;
        }
        public List<Reservation> GetReservations(DateTime date)
        {
            List<Reservation> result = new();

            Reservations RequestManager = new();

            result = RequestManager.GetReservations(date);

            return result;
        }
        public string GetMemberName(int memberID)
        {
            string result;

            Members MemberManager = new();

            result = MemberManager.GetMemberFullName(memberID);

            return result;
        }

        public int GetTimeSlotID(TimeSpan time)
        {
            Reservations ReservationManager = new();

            int TimeSlotID = ReservationManager.GetTimeSlotIDByTime(time);

            return TimeSlotID;
        }
        public int GetMemberIDByEmail(string email)
        {
            Members MemberManager = new();

            int MemberID = MemberManager.GetMemberIDByEmail(email);

            return MemberID;
        }

        public Member? GetMemberByEmail(string email)
        {
            Members memberManager = new();
            return memberManager.GetMemberByEmail(email);
        }

        public List<Member> GetAllMembers()
        {
            Members manager = new();
            return manager.GetAllMembers();
        }


    }
}
