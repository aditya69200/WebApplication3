using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace WebApplication3.Controllers
{
    [Authorize(Roles ="user")]
   
    public class DashboardController : Controller
    {
        private readonly SellerContext _context;
        public DashboardController(SellerContext context)
        {
            this._context = context;
        }
        public IActionResult Display()
        {
            return View();
        }
        [HttpGet]
        public IActionResult productmania()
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

            // Removed user-specific filter to get all products
            var productQuery = _context.ProductMasterData.AsQueryable();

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
                    p.ProductId,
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
        public IActionResult kkt(int id)
        {
            var data = _context.ProductMasterData
                .Where(p => p.ProductId == id)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.Description,
                    p.Category,
                    p.Brand,
                    Price = p.Price.ToString("F2"),
                    p.QuantityAvailable,
                    IsActive = p.IsActive ? "Active" : "Inactive",
                    p.CreatedAt,
                    p.UpdatedAt,
                    Picture = p.picture
                }).FirstOrDefault();

            if (data == null)
            {
                return NotFound();
            }

            return View(data);
        }
        public IActionResult productInfo()
        {
            return View();
        }


    }
}
