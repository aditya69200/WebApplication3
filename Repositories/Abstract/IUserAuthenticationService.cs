using WebApplication3.Models.Domain.Dto;
using WebApplication3.Repositories.Implementation;

namespace WebApplication3.Repositories.Abstract
{
    public interface IUserAuthenticationService
    {
        Task<Status> LoginAsync(LoginModel model);
        Task<Status> RegistraionAsync(RegistrationModel model);
        Task<Status> LogoutAsync();
    }
}
