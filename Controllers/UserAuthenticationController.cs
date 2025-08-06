using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using MimeKit;
using WebApplication3.Models;
using WebApplication3.Models.Domain.Dto;
using WebApplication3.Repositories.Abstract;
using WebApplication3.Repositories.OTPService;



namespace WebApplication3.Controllers
{
    public class UserAuthenticationController : Controller
    {
       private readonly IUserAuthenticationService _userAuthenticationService;
         private readonly OtpService _otpService;
        public UserAuthenticationController(IUserAuthenticationService service,OtpService otpService)
        {
            this._userAuthenticationService = service;
            this._otpService = otpService;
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
            bool isOtpValid = _otpService.VerifyOtp(model.email, model.Otp);

            if (!isOtpValid)
            {
                TempData["msg"] = "Invalid or expired OTP. Registration failed.";
                TempData["status"] = "error";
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
            bool isOtpValid = _otpService.VerifyOtp(model.email, model.Otp);

            if (!isOtpValid)
            {
                TempData["msg"] = "Invalid or expired OTP. Registration failed.";
                TempData["status"] = "error";
                return View(model);
            }

            var result = await _userAuthenticationService.RegistraionAsync(model);
            TempData["msg"] = result.Message;
            TempData["status"] = result.StatusCode == 1 ? "success" : "error";
            return RedirectToAction(nameof(Registration));
        }



        public async Task SendOtpEmailAsync(string email, string otp)
        {
            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse("eshopiee12@gmail.com"));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = "Your OTP Code";

            message.Body = new TextPart("plain")
            {
                Text = $"Your OTP is: {otp}"
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.gmail.com", 587, false); // TLS
            await smtp.AuthenticateAsync("aman6920022@gmail.com", "qpmp huao zwmt isxj"); // ⚠️ Do NOT hardcode passwords
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }

        public IActionResult OtpChecker()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GenerateOtp([FromBody] string email)
        {
            var otp = _otpService.GenerateOtp(email);
            await SendOtpEmailAsync(email, otp); // or send via SMS
            return Ok("OTP sent successfully"); 
        }


        public bool VerifyOtp(string email, string otp)
        {
            // Use email as key to verify OTP from your service
            return _otpService.VerifyOtp(email, otp);
        }



    }
}
