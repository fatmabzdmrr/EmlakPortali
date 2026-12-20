using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.Services;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    // Üyelik işlemleri: ASP.NET Core Identity (UserManager, SignInManager, RoleManager) ile.
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly INotyfService _notyf;
        private readonly IMapper _mapper;
        private readonly AdminNotificationService _adminNotifier;
        private readonly FavoriteRepository _favoriteRepository;
        private readonly ListingRequestRepository _requestRepository;
        private readonly CommentRepository _commentRepository;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, RoleManager<AppRole> roleManager,
            INotyfService notyf, IMapper mapper, AdminNotificationService adminNotifier,
            FavoriteRepository favoriteRepository, ListingRequestRepository requestRepository, CommentRepository commentRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _notyf = notyf;
            _mapper = mapper;
            _adminNotifier = adminNotifier;
            _favoriteRepository = favoriteRepository;
            _requestRepository = requestRepository;
            _commentRepository = commentRepository;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new LoginModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Kullanıcı adı veya e-posta ile giriş
            var user = await _userManager.FindByNameAsync(model.UserName)
                       ?? await _userManager.FindByEmailAsync(model.UserName);
            if (user == null)
            {
                ModelState.AddModelError("", "Kullanıcı adı / e-posta veya parola hatalı!");
                _notyf.Error("Kullanıcı adı / e-posta veya parola hatalı!");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.KeepMe, lockoutOnFailure: true);
            if (result.Succeeded)
            {
                _notyf.Success($"Hoş geldiniz, {user.FullName}");
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl)) return Redirect(model.ReturnUrl);
                if (await _userManager.IsInRoleAsync(user, AppRoles.Admin) || await _userManager.IsInRoleAsync(user, AppRoles.Editor)) return RedirectToAction("Index", "Admin");
                return RedirectToAction("Index", "Home");
            }
            if (result.IsLockedOut)
            {
                // Yönetici kilidi uzun süreli (100 yıl) verilir; hatalı deneme kilidi ise 3 dakikadır.
                if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.Now.AddYears(1))
                    ModelState.AddModelError("", "Hesabınız yönetici tarafından kilitlenmiştir. Bilgi için site yönetimiyle iletişime geçiniz.");
                else
                {
                    var end = user.LockoutEnd?.ToLocalTime().ToString("HH:mm");
                    ModelState.AddModelError("", $"Çok sayıda hatalı deneme yapıldı. Hesabınız {end} saatine kadar kilitlenmiştir!");
                }
                return View(model);
            }

            var failed = await _userManager.GetAccessFailedCountAsync(user);
            ModelState.AddModelError("", $"Kullanıcı adı / e-posta veya parola hatalı! Başarısız deneme: {failed}/5");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new AppUser
            {
                UserName = model.UserName.Trim(),
                Email = model.Email.Trim(),
                FullName = model.FullName.Trim(),
                PhoneNumber = model.PhoneNumber
            };
            var identityResult = await _userManager.CreateAsync(user, model.Password);
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors) ModelState.AddModelError("", item.Description);
                return View(model);
            }

            // Yeni üyeye varsayılan olarak "Uye" rolü verilir.
            if (!await _roleManager.RoleExistsAsync("Uye")) await _roleManager.CreateAsync(new AppRole { Name = "Uye" });
            await _userManager.AddToRoleAsync(user, "Uye");

            await _adminNotifier.NotifyAsync("Yeni üye", $"{user.FullName} ({user.UserName}) sisteme kayıt oldu.", "/User/Index", "fa-user-plus", "info");

            _notyf.Success("Üye kaydınız oluşturuldu. Oturum açabilirsiniz.");
            return RedirectToAction("Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _notyf.Information("Oturumunuz kapatıldı.");
            return RedirectToAction("Index", "Home");
        }

        // Üye hesabıyla oturum açıkken "Yönetici Girişi" seçilirse: üye oturumu kapatılır ve
        // yönetici giriş sayfası açılır. POST + antiforgery ile korunur (dışarıdan oturum kapatılamaz).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SwitchToAdmin()
        {
            if (User.IsInRole(AppRoles.Admin) || User.IsInRole(AppRoles.Editor)) return RedirectToAction("Index", "Admin");
            await _signInManager.SignOutAsync();
            _notyf.Information("Üye oturumu kapatıldı. Yönetici hesabıyla giriş yapabilirsiniz.");
            return RedirectToAction(nameof(Login), new { returnUrl = "/Admin" });
        }

        public IActionResult AccessDenied()
        {
            Response.StatusCode = 403;
            return View();
        }

        // ---------- Hesabım ----------
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            var model = _mapper.Map<ProfileModel>(user);
            await FillProfileCountsAsync(model, user.Id);
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            model.UserName = user.UserName;
            model.Created = user.Created;
            if (!ModelState.IsValid)
            {
                await FillProfileCountsAsync(model, user.Id);
                return View(model);
            }

            user.FullName = model.FullName.Trim();
            user.PhoneNumber = model.PhoneNumber;
            user.City = model.City;
            if (!string.Equals(user.Email, model.Email, StringComparison.OrdinalIgnoreCase))
            {
                var r = await _userManager.SetEmailAsync(user, model.Email.Trim());
                if (!r.Succeeded)
                {
                    foreach (var e in r.Errors) ModelState.AddModelError("", e.Description);
                    await FillProfileCountsAsync(model, user.Id);
                    return View(model);
                }
            }
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
                await FillProfileCountsAsync(model, user.Id);
                return View(model);
            }
            await _signInManager.RefreshSignInAsync(user); // çerezdeki ad soyad bilgisi yenilenir
            _notyf.Success("Hesap bilgileriniz güncellendi.");
            return RedirectToAction(nameof(Profile));
        }

        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword() => View();

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
                return View(model);
            }
            await _signInManager.RefreshSignInAsync(user);
            _notyf.Success("Parolanız değiştirildi.");
            return RedirectToAction(nameof(Profile));
        }

        private async Task FillProfileCountsAsync(ProfileModel model, string userId)
        {
            model.FavoriteCount = await _favoriteRepository.CountAsync(f => f.AppUserId == userId);
            model.RequestCount = await _requestRepository.CountAsync(r => r.AppUserId == userId);
            model.CommentCount = await _commentRepository.CountAsync(c => c.AppUserId == userId);
        }
    }
}
