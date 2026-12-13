
using FSD_Project_Saint_Pierre_.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FSD_Project_Saint_Pierre_.Controllers
{
    [Route("account")]
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpPost("login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string email, string password)
        {
            var result = await _signInManager.PasswordSignInAsync(
                email, password, false, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(email);

                if (user != null)
                {
                    if (await _userManager.IsInRoleAsync(user, "Staff"))
                        return LocalRedirect("/dashboard");
                }

                return LocalRedirect("/");
            }

            return LocalRedirect("/login?error=1");
        }
        [HttpPost("register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
        string firstName, string lastName,
        string email, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email))
            {
                return RegisterError("Please fill in all fields.");
            }

            if (password != confirmPassword)
                return RegisterError("Passwords do not match.");

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName.Trim(),
                LastName = lastName.Trim()
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                return RegisterError(
                    string.Join(" ", result.Errors.Select(e => e.Description)));
            }

            // Everyone who registers is a Customer. Never take the role from the form.
            await _userManager.AddToRoleAsync(user, "Customer");

            await _signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect("/");
        }

        private IActionResult RegisterError(string message) =>
            LocalRedirect("/register?error=" + Uri.EscapeDataString(message));
        [HttpPost("logout")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return LocalRedirect("/");
        }
    }
}
