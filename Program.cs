using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using IdentityApp.Data;
using IdentityApp.Models;
using IdentityApp.Config;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Rejestrowanie konfiguracji witryny
builder.Services.Configure<SiteConfiguration>(builder.Configuration.GetSection("SiteConfiguration"));

// Configure connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=(localdb)\\mssqllocaldb;Database=IdentityAppDb;Trusted_Connection=True;MultipleActiveResultSets=true";

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddRazorPages();

var app = builder.Build();

// Enable detailed error pages in all environments for debugging
app.UseDeveloperExceptionPage();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.Use(async (context, next) =>
{
    await next.Invoke();
});

app.MapRazorPages();

app.Run();
