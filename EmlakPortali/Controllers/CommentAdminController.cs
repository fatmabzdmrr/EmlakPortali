using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.Services;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    // Yorum onay sistemi (yönetici). Onay / ret / silme işlemleri jQuery AJAX ile yapılır.
    // Admin ve Editör erişebilir (Editör: ilan ve yorum yönetimi).
    [Authorize(Roles = AppRoles.Panel)]
    public class CommentAdminController : Controller
    {
        private readonly CommentRepository _commentRepository;
        private readonly IMapper _mapper;
        private readonly AdminNotificationService _adminNotifier;

        public CommentAdminController(CommentRepository commentRepository, IMapper mapper, AdminNotificationService adminNotifier)
        {
            _commentRepository = commentRepository;
            _mapper = mapper;
            _adminNotifier = adminNotifier;
        }

        public async Task<IActionResult> Index(CommentStatus? status)
        {
            var list = await _commentRepository.GetAllWithDetailsAsync(status);
            ViewBag.Status = status;
            return View(_mapper.Map<List<CommentModel>>(list));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetStatus(int id, CommentStatus status)
        {
            if (!Enum.IsDefined(typeof(CommentStatus), status))
                return Json(new ResultModel { Status = false, Message = "Geçersiz durum!" });
            var comment = await _commentRepository.GetByIdAsync(id);
            if (comment == null) return Json(new ResultModel { Status = false, Message = "Yorum bulunamadı!" });

            comment.Status = status;
            comment.IsActive = status == CommentStatus.Onaylandi;
            comment.Updated = DateTime.Now;
            await _commentRepository.UpdateAsync(comment);
            await _adminNotifier.PushStatsAsync($"Yorum #{id}: {status.GetDisplayName()}");
            return Json(new ResultModel { Status = true, Message = $"Yorum '{status.GetDisplayName()}' olarak işaretlendi.", Data = new { statusText = status.GetDisplayName(), status = (int)status } });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _commentRepository.AnyAsync(c => c.Id == id))
                return Json(new ResultModel { Status = false, Message = "Yorum bulunamadı!" });
            await _commentRepository.DeleteAsync(id);
            await _adminNotifier.PushStatsAsync("Bir yorum silindi.");
            return Json(new ResultModel { Status = true, Message = "Yorum silindi." });
        }
    }
}
