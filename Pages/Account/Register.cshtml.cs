using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using IdentityApp.Models;
using IdentityApp.Config;
using Microsoft.Extensions.Options;

namespace IdentityApp.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IOptionsSnapshot<SiteConfiguration> _siteConfig;
        public string InstanceName { get; set; } = string.Empty;

        public RegisterModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IOptionsSnapshot<SiteConfiguration> siteConfig)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _siteConfig = siteConfig;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();
        public string ErrorMessage { get; set; } = string.Empty;

        public class InputModel
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet() 
        {
            InstanceName = _siteConfig.Value.InstanceName;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Input.Password != Input.ConfirmPassword)
            {
                ErrorMessage = "Passwords do not match.";
                return Page();
            }

            var user = new ApplicationUser { UserName = Input.Email, Email = Input.Email };
            var result = await _userManager.CreateAsync(user, Input.Password);
            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToPage("/Index");
            }
            ErrorMessage = string.Join("; ", result.Errors.Select(e => e.Description));
            return Page();
        }
    }
}
