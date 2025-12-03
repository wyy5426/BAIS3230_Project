namespace BAIS3130_Demonstration.Domain
{
    public class User
    {
        public string UserName { get; set; } = string.Empty;
        public int? MemberID { get; set; }
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
