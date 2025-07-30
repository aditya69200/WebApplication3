using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Dynamic.Core;
using WebApplication3.Models.Domain.Dto;
using WebApplication3.Repositories.Implementation;



namespace WebApplication3.Controllers
{
    [Authorize(Roles ="admin")]
    public class AdminController : Controller
    {
        private readonly DatabaseContext _databaseContext;
        
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SqlHelperSeller _sellerquery;
        public AdminController(DatabaseContext databaseContext,UserManager<ApplicationUser> userManager,SqlHelperSeller seller) { 
           this._databaseContext = databaseContext;
            this._userManager = userManager;
            this._sellerquery = seller;
           
        }
        public IActionResult Admin()
        {
            return View();
        }
        public IActionResult UserManage()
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

        [HttpPost]
        public IActionResult DeleteUser(string id)
        {
            var user = _databaseContext.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            _databaseContext.Users.Remove(user);
            _databaseContext.SaveChanges();

            return Ok(new { message = "User deleted successfully" });
        }
        [HttpGet]
        public IActionResult GetUserById(string id)
        {
            var user = _databaseContext.Users
                .Where(u => u.Id == id)
                .Select(u => new {
                    u.Id,
                    u.UserName,
                    u.Email,
                    u.name
                })
                .FirstOrDefault();

            if (user == null)
                return NotFound();

            return Json(user);
        }

        [HttpPost]
        public IActionResult EditUser([FromBody]UserModel model)
        {
            var user = _databaseContext.Users.FirstOrDefault(u => u.Id == model.Id);
            if (user == null)
                return NotFound(new { message = "User not found" });

            user.UserName = model.Name;
            user.Email = model.Email;
            user.name = model.UserName;
            _databaseContext.SaveChanges();

            return Ok(new { message = "User updated successfully" });
        }
        public IActionResult OrderManagement()
        {
            string query = @"
        SELECT 
            p.UserId,
            c.OrderId,
            c.ShippingStatus
        FROM 
            ProductMasterData AS p
        JOIN 
            ProductItems AS c ON p.ProductId = c.ProductId";

            DataTable dt = _sellerquery.RunQuery(query);

            return View(dt);
        }
        [HttpPost]
        public IActionResult UpdateShippingStatus(string orderId, string status)
        {
            string updateQuery = $@"
        UPDATE ProductItems 
        SET ShippingStatus = '{status}' 
        WHERE OrderId = '{orderId}'";

            _sellerquery.RunQuery(updateQuery); // reuse same RunQuery for simplicity

            return Json(new { success = true });
        }

    }
}
