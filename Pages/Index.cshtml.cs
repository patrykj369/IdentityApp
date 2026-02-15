using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using IdentityApp.Models;
using IdentityApp.Config;
using Microsoft.Extensions.Options;

namespace IdentityApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IOptionsSnapshot<SiteConfiguration> _siteConfig;
        public string InstanceName { get; set; } = string.Empty;

        public IndexModel(IOptionsSnapshot<SiteConfiguration> siteConfig)
        {
            _siteConfig = siteConfig;
        }

        public void OnGet()
        {
            InstanceName = _siteConfig.Value.InstanceName;
        }
    }
}
