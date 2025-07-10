using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using WebApplication3.Models.Domain.Dto;
using WebApplication3.Repositories.Abstract;

namespace WebApplication3.Repositories.Implementation
{
    public class UserAuthenticationService : IUserAuthenticationService
    {
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public UserAuthenticationService(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        public async Task<Status> LoginAsync(LoginModel model)
        {
            var status = new Status();
            var user = await userManager.FindByNameAsync(model.UserName);

            if (user == null)
            {
                status.StatusCode = 0;
                status.Message = "Invalid username";
                return status;
            }

            if (!await userManager.CheckPasswordAsync(user, model.Password))
            {
                status.StatusCode = 0;
                status.Message = "Invalid password";
                return status;
            }

            var signInResult = await signInManager.PasswordSignInAsync(user, model.Password, false, true);

            if (signInResult.Succeeded)
            {
                status.StatusCode = 1;
                status.Message = "Login successfully";
                return status;
            }
            else if (signInResult.IsLockedOut)
            {
                status.StatusCode = 0;
                status.Message = "User is locked out";
                return status;
            }
            else
            {
                status.StatusCode = 0;
                status.Message = "Login failed";
                return status;
            }
        }

        public async Task<Status> LogoutAsync()
        {
            await signInManager.SignOutAsync();
            return new Status
            {
                StatusCode = 1,
                Message = "Logged out successfully"
            };
        }

        public async Task<Status> RegistraionAsync(RegistrationModel model)
        {
            var status = new Status();
            var userExists = await userManager.FindByNameAsync(model.Username);

            if (userExists != null)
            {
                status.StatusCode = 0;
                status.Message = "User already exists";
                return status;
            }

            ApplicationUser user = new ApplicationUser
            {
                SecurityStamp = Guid.NewGuid().ToString(),
                name = model.name,
                Email = model.email,
                UserName = model.Username, // Corrected casing
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, model.password);

            if (!result.Succeeded)
            {
                status.StatusCode = 0;
                status.Message = "User creation failed";
                return status;
            }

            if (!await roleManager.RoleExistsAsync(model.role))
            {
                await roleManager.CreateAsync(new IdentityRole(model.role));
            }

            if (await roleManager.RoleExistsAsync(model.role))
            {
                await userManager.AddToRoleAsync(user, model.role);
            }

            status.StatusCode = 1;
            status.Message = "User registered successfully";
            return status;
        }
    }
}
