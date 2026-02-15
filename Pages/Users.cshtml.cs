using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using IdentityApp.Models;
using IdentityApp.Data;
using IdentityApp.Config;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace IdentityApp.Pages
{
    [Authorize]
    public class UsersModel : PageModel
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IOptionsSnapshot<SiteConfiguration> _siteConfig;
        public List<ApplicationUser> Users { get; set; } = new();
        public string InstanceName { get; set; } = string.Empty;

        public UsersModel(ApplicationDbContext dbContext, IOptionsSnapshot<SiteConfiguration> siteConfig)
        {
            _dbContext = dbContext;
            _siteConfig = siteConfig;
        }

        public async Task OnGetAsync()
        {
            InstanceName = _siteConfig.Value.InstanceName;
            Users = await _dbContext.Users.OrderBy(u => u.Email).ToListAsync();
        }
    }
}
