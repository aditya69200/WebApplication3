using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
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
        private readonly SellerContext _SellerContext;
        public AdminController(DatabaseContext databaseContext,UserManager<ApplicationUser> userManager,SqlHelperSeller seller,SellerContext scontetx) { 
           this._databaseContext = databaseContext;
            this._userManager = userManager;
            this._sellerquery = seller;
            this._SellerContext = scontetx;
           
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

        public IActionResult ProductList()
        {
            return View(); // The view will call AJAX to get data
        }


        [HttpPost]
        public JsonResult GetAllProductsServerSide()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault());
            var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault());
            var searchValue = Request.Form["search[value]"].FirstOrDefault()?.Trim();

            // Base query
            var query = _SellerContext.ProductMasterData.AsQueryable();

            // Filter
            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(p =>
                    p.ProductName.Contains(searchValue) ||
                    p.Description.Contains(searchValue));
            }

            int totalRecords = _SellerContext.ProductMasterData.Count();
            int filteredRecords = query.Count();

            // Pagination and ordering
            var data = query
                .OrderByDescending(p => p.CreatedAt)
                .Skip(start)
                .Take(length)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.Description,
                    p.Price,
                    p.Brand,
                    p.Category,
                    p.picture,
                    p.CreatedAt,
                    p.UserId,
                    p.IsActive,
                    p.QuantityAvailable,
                    p.UpdatedAt
                })
                .ToList();

            return Json(new
            {
                draw = draw,
                recordsTotal = totalRecords,
                recordsFiltered = filteredRecords,
                data = data
            });
        }

       
        [HttpPost]
        public JsonResult DeleteProduct(string id)
        {
            try
            {
                if (!int.TryParse(id, out int productId))
                {
                    return Json(new { success = false, message = "Invalid Product ID format." });
                }

                var product = _SellerContext.ProductMasterData.FirstOrDefault(p => p.ProductId == productId);

              

                _SellerContext.ProductMasterData.Remove(product);
                _SellerContext.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        public IActionResult AllHelp()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetAllHelpServerSide()
        {
            var draw = HttpContext.Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var sortColumnIndex = Request.Form["order[0][column]"].FirstOrDefault();
            var sortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            var helpQuery = _SellerContext.Help.AsQueryable(); // Or your context

            if (!string.IsNullOrEmpty(searchValue))
            {
                helpQuery = helpQuery.Where(h =>
                    h.HelpId.Contains(searchValue) ||
                    h.Message.Contains(searchValue) ||
                    h.UserId.Contains(searchValue));
            }

            var totalRecords = helpQuery.Count();

            // Optional: sort
            if (sortColumnIndex == "0" && sortDirection == "desc")
                helpQuery = helpQuery.OrderByDescending(h => h.HelpId);
            else
                helpQuery = helpQuery.OrderBy(h => h.HelpId);

            var data = helpQuery.Skip(skip).Take(pageSize).ToList();

            return Json(new
            {
                draw = draw,
                recordsFiltered = totalRecords,
                recordsTotal = totalRecords,
                data = data
            });
        }



    }
}
