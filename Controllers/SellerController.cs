using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models.SellerModels;

namespace WebApplication3.Controllers
{
    public class SellerController : Controller
    { 
        private readonly SellerContext _context;
        public SellerController(SellerContext pdata)
        {
            _context = pdata;
        }
        public IActionResult getseller()
        {
            return View();
        }

    }
}
