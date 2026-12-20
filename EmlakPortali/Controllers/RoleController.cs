using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    // Rol (yetki) yönetimi: RoleManager ile. Admin, Editor ve Uye sistem rolleri silinemez / yeniden adlandırılamaz.
    // Yalnızca Admin (Editör bu sayfalara erişemez).
    [Authorize(Roles = AppRoles.Admin)]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager, IMapper mapper, INotyfService notify)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _mapper = mapper;
            _notify = notify;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
            var models = _mapper.Map<List<RoleModel>>(roles);
            foreach (var m in models) m.UserCount = (await _userManager.GetUsersInRoleAsync(m.Name)).Count;
            return View(models);
        }

        public IActionResult Add() => View(new RoleModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RoleModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _roleManager.CreateAsync(new AppRole { Name = model.Name.Trim(), Description = model.Description });
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
                return View(model);
            }
            _notify.Success("Rol eklendi.");
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return NotFound();
            return View(_mapper.Map<RoleModel>(role));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(RoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id ?? "");
            if (role == null) return NotFound();
            var isSystem = AppRoles.IsSystem(role.Name);
            if (isSystem) model.Name = role.Name!; // sistem rolünün adı değiştirilemez
            if (!ModelState.IsValid) return View(model);

            role.Name = model.Name.Trim();
            role.Description = model.Description;
            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
                return View(model);
            }
            _notify.Success("Rol güncellendi.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return NotFound();
            if (AppRoles.IsSystem(role.Name))
            {
                _notify.Error("Sistem rolleri (Admin, Editor, Uye) silinemez!");
                return RedirectToAction(nameof(Index));
            }
            if ((await _userManager.GetUsersInRoleAsync(role.Name!)).Count > 0)
            {
                _notify.Error("Bu role atanmış kullanıcılar var. Önce kullanıcıların rolünü değiştiriniz.");
                return RedirectToAction(nameof(Index));
            }
            await _roleManager.DeleteAsync(role);
            _notify.Success("Rol silindi.");
            return RedirectToAction(nameof(Index));
        }
    }
}
