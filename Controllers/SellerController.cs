using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using WebApplication3.Models.Domain.Dto;
using WebApplication3.Models.SellerModels;
using System.Linq.Dynamic.Core;
using System.Data;
using Org.BouncyCastle.Bcpg;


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

            int saveResult = await _context.SaveChangesAsync();

            if (saveResult > 0)
            {
                TempData["SuccessMessage"] = "Product added successfully!";
            }
            else
            {
                TempData["SuccessMessage"] = "Product could not be added.";
            }

            return RedirectToAction("ProductAddForm");
        }
       public IActionResult ProductList()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetAllProductsServerSide()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault());
            var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault());
            var searchValue = Request.Form["search[value]"].FirstOrDefault()?.Trim();

            // Get current logged-in user ID
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            // Base query: only products for this user
            var query = _context.ProductMasterData
                                .Where(p => p.UserId == userId)
                                .AsQueryable();

            // Filter
            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(p =>
                    p.ProductName.Contains(searchValue) ||
                    p.Description.Contains(searchValue));
            }

            int totalRecords = _context.ProductMasterData.Count(p => p.UserId == userId);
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


        public IActionResult Help()
        {
            return View();
        }
        [HttpPost]
       
        public IActionResult Help(Help model)
        {
           string userid= User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var help = new Help
            {
                HelpId = Guid.NewGuid().ToString(),
                Message = model.Message,
                UserId = userid
            };

            _context.Help.Add(help);
            _context.SaveChanges();

            TempData["Success"] = "Your message has been submitted!";
            return RedirectToAction("Help");
        }


    }
}
