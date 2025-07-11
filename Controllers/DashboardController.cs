using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{
    [Authorize(Roles ="User")]
   
    public class DashboardController : Controller
    {
        public IActionResult Display()
        {
            return View();
        }
    }
}
