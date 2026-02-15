using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using IdentityApp.Models;
using IdentityApp.Config;
using Microsoft.Extensions.Options;

namespace IdentityApp.Pages.Account
{
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IOptionsSnapshot<SiteConfiguration> _siteConfig;
        public string InstanceName { get; set; } = string.Empty;

        public LogoutModel(SignInManager<ApplicationUser> signInManager, IOptionsSnapshot<SiteConfiguration> siteConfig)
        {
            _signInManager = signInManager;
            _siteConfig = siteConfig;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            InstanceName = _siteConfig.Value.InstanceName;
            await _signInManager.SignOutAsync();
            return RedirectToPage("/Index");
        }
    }
}
