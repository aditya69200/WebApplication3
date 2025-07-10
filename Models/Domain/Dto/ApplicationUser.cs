using Microsoft.AspNetCore.Identity;
using WebApplication3.Models.SellerModels;

namespace WebApplication3.Models.Domain.Dto
{
    public class ApplicationUser:IdentityUser
    {
        public string name {  get; set; }
        public ICollection<productmasterdata> Products { get; set; }

    }
}
