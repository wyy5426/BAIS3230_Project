using BAIS3130_Demonstration.Domain;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace BAIS3130_Demonstration.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty, Required]
        public string UserName { get; set; } = string.Empty;
        [BindProperty]
        public string? MemberID { get; set; } = null;
        [BindProperty, Required]
        public string? Email { get; set; } = string.Empty;
        [BindProperty, DataType(DataType.Password)]
        public string? Password { get; set; } = string.Empty;
        [BindProperty, Required]
        public string? Role { get; set; } = string.Empty;
        public string? Message { get; set; }
        public string? ReturnUrl { get; set; }

        public string CalculateHash(string input)
        {
            var salt = GenerateSalt(16);

            var bytes = KeyDerivation.Pbkdf2(input, salt, KeyDerivationPrf.HMACSHA512, 10000, 16);

            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(bytes)}";
        }

        private static byte[] GenerateSalt(int length)
        {
            var salt = new byte[length];

            using (var random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            return salt;
        }


        public void OnPost()
        {
            if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password) ||
                string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Role))
            {
                Message = "Please fill in all fields.";
            }
            else
            {
                var NewUser = new User
                {
                    UserName = UserName,
                    Password = CalculateHash(Password),
                    Email = Email,
                    Role = Role,
                    MemberID = int.TryParse(MemberID, out int result) ? result : (int?)null
                };

                SecurityManager securityManager = new SecurityManager();
                try
                {
                    bool confirmation = securityManager.RegisterNewUser(NewUser);
                    if (confirmation)
                    {
                        Message = "User registered successfully.";
                    }
                    else
                    {
                        Message = "Failed to register the user. Please try again.";
                    }
                }
                catch (Exception ex)
                {
                    Message = ex.Message + Email;
                }
            }
        }
    }
}
