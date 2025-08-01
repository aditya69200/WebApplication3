using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models.Domain.Dto;
using WebApplication3.Repositories.Abstract;


namespace WebApplication3.Controllers
{
    public class UserAuthenticationController : Controller
    {
       private readonly IUserAuthenticationService _userAuthenticationService;
        public UserAuthenticationController(IUserAuthenticationService service)
        {
            this._userAuthenticationService = service;
           
        }
       

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _userAuthenticationService.LoginAsync(model);
            if (result.StatusCode == 1 && User.IsInRole("user")) 
            {
                return RedirectToAction("Display","Dashboard");
            }
            else if(result.StatusCode == 1 && User.IsInRole("Seller"))
            {
                return RedirectToAction("ProductAddForm", "Seller");
            }
            else if (result.StatusCode == 1 && User.IsInRole("admin"))
            {
                return RedirectToAction("Admin", "Admin");
            }
            else
            {
                TempData["msg"] = result.Message;
                return RedirectToAction(nameof(Login));
            }
        }
       
        public async Task<IActionResult> Logout()
        {
            await _userAuthenticationService.LogoutAsync();
            return RedirectToAction( "Login", "UserAuthentication"); // Redirects to Account/Login
        }
        public async Task<IActionResult> Reg()
        {
            var model = new RegistrationModel
            {
                Username = "Sarthak5",
                name = "Aditya Kulshrestha",
                email = "Aditya692002@gmail.com",
                password = "Sarthak@123"
            };
            model.role = "admin";
            var result = await _userAuthenticationService.RegistraionAsync(model);
            return Ok(result);
        }
        public IActionResult Registration()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Registration(RegistrationModel model)
        {
            model.role = "user";
            if (ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _userAuthenticationService.RegistraionAsync(model);
            TempData["msg"]=result.Message;
            TempData["status"] = result.StatusCode == 1 ? "success" : "error";
            return RedirectToAction(nameof(Registration));

        }
        public IActionResult ResisterSeller()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ResisterSeller(RegistrationModel model)
        {
            model.role = "Seller";
            if (ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _userAuthenticationService.RegistraionAsync(model);
            TempData["msg"] = result.Message;
            TempData["status"] = result.StatusCode == 1 ? "success" : "error";
            return RedirectToAction(nameof(Registration));
        }

    }
}
