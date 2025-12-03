using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;
using BAIS3130_Demonstration.Domain;
using Microsoft.IdentityModel.Tokens;

namespace BAIS3130_Demonstration.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty, Required]
        public string Email { get; set; } = string.Empty;
        [BindProperty, DataType(DataType.Password), Required]
        public string Password { get; set; } = string.Empty;
        public string? Message { get; set; }
        public string? ReturnUrl { get; set; }

        public bool CheckMatch(string hash, string input)
        {
            try
            {
                var parts = hash.Split(':');

                var salt = Convert.FromBase64String(parts[0]);

                var bytes = KeyDerivation.Pbkdf2(input, salt, KeyDerivationPrf.HMACSHA512, 10000, 16);

                return parts[1].Equals(Convert.ToBase64String(bytes));
            }
            catch
            {
                return false;
            }
        }

        public async Task<IActionResult> OnPost(string? returnUrl = null)
        {
            User existingUser = new();
            SecurityManager securityManager = new();
            ReturnUrl = returnUrl;
            existingUser = securityManager.FindExistingUser(Email);

            if (!existingUser.Password.IsNullOrEmpty())
            {
                if (CheckMatch(existingUser.Password, Password))
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Email, existingUser.Email),
                        new Claim(ClaimTypes.Name, existingUser.UserName)
                    };
                    var claimsIdentity = new ClaimsIdentity(claims,
                        CookieAuthenticationDefaults.AuthenticationScheme);

                    claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, existingUser.Role));

                    AuthenticationProperties authProperties = new AuthenticationProperties();

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity), authProperties);

                    if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                    {
                        return LocalRedirect(ReturnUrl);
                    }

                    return RedirectToPage("/Admin/Index");
                }
            }
            Message = "Email and password do not match. Please try again!";
            return Page();
        }
        public void OnGet(string? returnUrl = null)
        {
        }
    }
}

