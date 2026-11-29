using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAdminRepository _repository;
        private readonly IPasswordHasher<AdminUser> _passwordHasher;

        public AccountController(
            IAdminRepository repository,
            IPasswordHasher<AdminUser> passwordHasher)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var admin = _repository.GetByUsername(model.Username);

            if (admin == null ||
                _passwordHasher.VerifyHashedPassword(
                    admin,
                    admin.PasswordHash,
                    model.Password) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("",
                    "Kullanıcı adı veya şifre hatalı.");

                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    admin.Id.ToString()),

                new Claim(ClaimTypes.Name,
                    admin.Username),

                new Claim(ClaimTypes.Role,
                    admin.Role)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe
                });

            return RedirectToAction("Index", "Property");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Property");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return Content("Bu sayfaya erişim yetkiniz bulunmamaktadır.");
        }
    }
}