using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using WebApplication3.Models.Domain.Dto;
using WebApplication3.Models.SellerModels;
using System.Linq.Dynamic.Core;
using System.Data;


namespace WebApplication3.Controllers
{
    [Authorize(Roles = "Seller")]
    public class SellerController : Controller
    {
        private readonly SellerContext _context;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SqlHelperSeller _sellerquery;
        public SellerController(SellerContext pdata, UserManager<ApplicationUser> userManager, SqlHelperSeller sellerquery)
        {
            _context = pdata;
            this.userManager = userManager;
            _sellerquery = sellerquery;
        }
        public IActionResult getseller()
        {
            return View();
        }
        public IActionResult ProductAddForm()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ProductAddForm(productmasterdata model, IFormFile ProductImage)
        {
            if (ProductImage != null && ProductImage.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await ProductImage.CopyToAsync(memoryStream);
                    byte[] fileBytes = memoryStream.ToArray();
                    model.picture = Convert.ToBase64String(fileBytes);
                }
            }

            string userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(); // Ensure user is logged in
            }

            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound("User does not exist.");
            }

            model.UserId = userId;
           // Set the user property if needed
            _context.ProductMasterData.Add(model);
            await _context.SaveChangesAsync(); // Use async
            return View(model);
        }
       public IActionResult ProductList()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ProductListpp()
        {
            var draw = Request.Query["draw"].FirstOrDefault();
            var start = Request.Query["start"].FirstOrDefault();
            var length = Request.Query["length"].FirstOrDefault();
            var sortColumnIndex = Request.Query["order[0][column]"];
            var sortColumn = Request.Query[$"columns[{sortColumnIndex}][data]"];
            var sortDirection = Request.Query["order[0][dir]"].FirstOrDefault();
            var searchValue = Request.Query["search[value]"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 10;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            string userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var productQuery = _context.ProductMasterData
                .Where(p => p.UserId == userId);

            if (!string.IsNullOrEmpty(searchValue))
            {
                productQuery = productQuery.Where(p =>
                    p.ProductName.Contains(searchValue) ||
                    p.Description.Contains(searchValue) ||
                    p.Category.Contains(searchValue) ||
                    p.Brand.Contains(searchValue)
                );
            }

            int recordsTotal = productQuery.Count();

            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                try
                {
                    productQuery = productQuery.OrderBy($"{sortColumn} {sortDirection}");
                }
                catch
                {
                    productQuery = productQuery.OrderBy(p => p.CreatedAt);
                }
            }
            else
            {
                productQuery = productQuery.OrderBy(p => p.CreatedAt);
            }

            var data = productQuery.Skip(skip).Take(pageSize).ToList();

            return Json(new
            {
                draw = draw,
                recordsFiltered = recordsTotal,
                recordsTotal = recordsTotal,
                data = data.Select(p => new {
                    p.ProductName,
                    p.Description,
                    p.Category,
                    p.Brand,
                    Price = p.Price.ToString("F2"),
                    p.QuantityAvailable,
                    IsActive = p.IsActive ? "Active" : "Inactive",
                    p.CreatedAt,
                    UpdatedAt = p.UpdatedAt?.ToString("dd-MM-yyyy") ?? "-",
                    Picture = p.picture
                })
            });
        }
       


    }
}
