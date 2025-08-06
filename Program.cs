using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Controllers;
using WebApplication3.Models.Domain.Dto;
using WebApplication3.Repositories.Abstract;
using WebApplication3.Repositories.Implementation;
using WebApplication3.Repositories.OTPService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<SellerContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("sonn")));

builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("conn")));
// Configure the HTTP request pipeline.

//for identity

builder.Services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<DatabaseContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(op => op.LoginPath = "/UserAuthentication/Login");
builder.Services.AddScoped<IUserAuthenticationService,UserAuthenticationService>();
builder.Services.AddScoped<SqlHelper>();
builder.Services.AddScoped<SqlHelperSeller>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Set session timeout
    options.SlidingExpiration = true; // Extend session if user is active
    options.LoginPath = "/UserAuthentication/Login"; // optional
    options.AccessDeniedPath = "/Account/AccessDenied"; // optional
});
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<OtpService>();
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=UserAuthentication}/{action=Login}/{id?}");

app.Run();
