using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Services;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    // Kullanıcı yönetimi. Hocanın projesinde User görünümleri vardı ancak UserController yazılmamıştı;
    // burada UserManager ve RoleManager ile eksiksiz olarak tamamlandı.
    // Yalnızca Admin (Editör bu sayfalara erişemez).
    [Authorize(Roles = AppRoles.Admin)]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;
        private readonly AdminNotificationService _adminNotifier;

        public UserController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IMapper mapper, INotyfService notify, AdminNotificationService adminNotifier)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
            _notify = notify;
            _adminNotifier = adminNotifier;
        }

        public async Task<IActionResult> Index(string? q, string? role)
        {
            var query = _userManager.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(u => u.UserName!.Contains(q) || u.Email!.Contains(q) || u.FullName.Contains(q));
            var users = await query.OrderByDescending(u => u.Created).ToListAsync();

            var models = new List<UserModel>();
            foreach (var u in users)
            {
                var m = _mapper.Map<UserModel>(u);
                m.Roles = (await _userManager.GetRolesAsync(u)).ToList();
                if (string.IsNullOrEmpty(role) || m.Roles.Contains(role)) models.Add(m);
            }
            ViewBag.Roles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
            ViewBag.Q = q;
            ViewBag.Role = role;
            return View(models);
        }

        public async Task<IActionResult> Add()
        {
            ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
            return View(new UserModel { Roles = new List<string> { "Uye" } });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(UserModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password)) ModelState.AddModelError(nameof(model.Password), "Parola giriniz!");
            if (!ModelState.IsValid)
            {
                ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
                return View(model);
            }

            var user = new AppUser { UserName = model.UserName.Trim(), Email = model.Email.Trim(), FullName = model.FullName.Trim(), PhoneNumber = model.PhoneNumber, City = model.City, EmailConfirmed = true };
            var result = await _userManager.CreateAsync(user, model.Password!);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
                ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
                return View(model);
            }
            var roles = model.Roles.Where(r => _roleManager.Roles.Any(x => x.Name == r)).ToList();
            if (roles.Count == 0) roles.Add("Uye");
            await _userManager.AddToRolesAsync(user, roles);

            await _adminNotifier.PushStatsAsync($"Kullanıcı eklendi: {user.UserName}");
            _notify.Success("Kullanıcı eklendi.");
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            var model = _mapper.Map<UserModel>(user);
            model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id ?? "");
            if (user == null) return NotFound();
            ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
            if (!ModelState.IsValid) return View(model);

            var currentRoles = await _userManager.GetRolesAsync(user);
            var isSelf = user.Id == _userManager.GetUserId(User);
            if (isSelf && currentRoles.Contains("Admin") && !model.Roles.Contains("Admin"))
            {
                ModelState.AddModelError("", "Kendi hesabınızdan Admin rolünü kaldıramazsınız!");
                return View(model);
            }

            user.FullName = model.FullName.Trim();
            user.UserName = model.UserName.Trim();
            user.Email = model.Email.Trim();
            user.PhoneNumber = model.PhoneNumber;
            user.City = model.City;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
                return View(model);
            }

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var pr = await _userManager.ResetPasswordAsync(user, token, model.Password);
                if (!pr.Succeeded)
                {
                    foreach (var e in pr.Errors) ModelState.AddModelError(nameof(model.Password), e.Description);
                    return View(model);
                }
            }

            // Rol ve yetki ataması
            var selected = model.Roles.Where(r => _roleManager.Roles.Any(x => x.Name == r)).ToList();
            await _userManager.RemoveFromRolesAsync(user, currentRoles.Except(selected));
            await _userManager.AddToRolesAsync(user, selected.Except(currentRoles));
            // Rol değişikliğinin kullanıcının açık oturumuna yansıması için güvenlik damgası yenilenir.
            await _userManager.UpdateSecurityStampAsync(user);

            _notify.Success("Kullanıcı güncellendi.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            if (user.Id == _userManager.GetUserId(User))
            {
                _notify.Error("Kendi hesabınızı kilitleyemezsiniz!");
                return RedirectToAction(nameof(Index));
            }
            var locked = user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.Now;
            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, locked ? null : DateTimeOffset.Now.AddYears(100));
            await _userManager.UpdateSecurityStampAsync(user);
            _notify.Success(locked ? "Kullanıcının kilidi açıldı." : "Kullanıcı kilitlendi (oturum açamaz).");
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            // Onay sayfası hiç açılmadan uyarılır (POST tarafında da aynı kontrol vardır).
            if (user.Id == _userManager.GetUserId(User))
            {
                _notify.Error("Kendi hesabınızı silemezsiniz!");
                return RedirectToAction(nameof(Index));
            }
            var model = _mapper.Map<UserModel>(user);
            model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            if (user.Id == _userManager.GetUserId(User))
            {
                _notify.Error("Kendi hesabınızı silemezsiniz!");
                return RedirectToAction(nameof(Index));
            }
            if (await _userManager.IsInRoleAsync(user, "Admin") && (await _userManager.GetUsersInRoleAsync("Admin")).Count <= 1)
            {
                _notify.Error("Sistemdeki son yönetici silinemez!");
                return RedirectToAction(nameof(Index));
            }
            var result = await _userManager.DeleteAsync(user); // favori, talep ve yorumları cascade ile silinir
            if (!result.Succeeded)
            {
                _notify.Error(string.Join(" ", result.Errors.Select(e => e.Description)));
                return RedirectToAction(nameof(Index));
            }
            await _adminNotifier.PushStatsAsync($"Kullanıcı silindi: {user.UserName}");
            _notify.Success("Kullanıcı silindi.");
            return RedirectToAction(nameof(Index));
        }
    }
}
