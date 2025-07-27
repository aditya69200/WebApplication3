using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models.Domain.Dto;
using System.Linq.Dynamic.Core;
using WebApplication3.Repositories.Implementation;
using Microsoft.AspNetCore.Identity;



namespace WebApplication3.Controllers
{
    [Authorize(Roles ="admin")]
    public class AdminController : Controller
    {
        private readonly DatabaseContext _databaseContext;
        
        private readonly UserManager<ApplicationUser> _userManager;
        public AdminController(DatabaseContext databaseContext,UserManager<ApplicationUser> userManager) { 
           this._databaseContext = databaseContext;
            this._userManager = userManager;
           
        }
        public IActionResult Admin()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> LoadUsers()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][data]"].FirstOrDefault();
            var sortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            var users = _userManager.Users.ToList(); // Load all users first
            var userList = new List<dynamic>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userList.Add(new
                {
                    user.Id,
                    user.UserName,
                    user.Email,
                    user.name,
                    user.PasswordHash, // just showing hash — not real password
                    Role = string.Join(", ", roles)
                });
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                userList = userList.Where(u =>
                    u.UserName.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
                    u.Name.Contains(searchValue, StringComparison.OrdinalIgnoreCase) ||
                    u.Role.Contains(searchValue, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                // Optional: add dynamic sorting using reflection or manually sort by column
            }

            var data = userList.Skip(skip).Take(pageSize).ToList();
            int totalRecords = userList.Count;

            return Json(new
            {
                draw,
                recordsFiltered = totalRecords,
                recordsTotal = totalRecords,
                data
            });
        }


    }
}
