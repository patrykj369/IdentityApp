using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using IdentityApp.Models;
using IdentityApp.Config;
using Microsoft.Extensions.Options;

namespace IdentityApp.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IOptionsSnapshot<SiteConfiguration> _siteConfig;
        public string InstanceName { get; set; } = string.Empty;

        public LoginModel(SignInManager<ApplicationUser> signInManager, IOptionsSnapshot<SiteConfiguration> siteConfig)
        {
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
            public bool RememberMe { get; set; }
        }

        public void OnGet() 
        {
            InstanceName = _siteConfig.Value.InstanceName;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                return RedirectToPage("/Index");
            }
            ErrorMessage = "Invalid login attempt.";
            return Page();
        }
    }
}
