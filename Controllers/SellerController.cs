using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using WebApplication3.Models.Domain.Dto;
using WebApplication3.Models.SellerModels;

namespace WebApplication3.Controllers
{
    [Authorize(Roles = "Seller")]
    public class SellerController : Controller
    {
        private readonly SellerContext _context;
        private readonly UserManager<ApplicationUser> userManager;
        public SellerController(SellerContext pdata, UserManager<ApplicationUser> userManager)
        {
            _context = pdata;
            this.userManager = userManager;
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
            model.User= user; // Set the user property if needed
            _context.ProductMasterData.Add(model);
            await _context.SaveChangesAsync(); // Use async
            return View(model);
        }

    }
}
