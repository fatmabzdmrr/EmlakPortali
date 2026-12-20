using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.Services;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    // İletişim formundan gelen mesajlar (yalnızca Admin rolü). Okundu işaretleme ve silme jQuery AJAX ile yapılır.
    // Yalnızca Admin (Editör bu sayfalara erişemez).
    [Authorize(Roles = AppRoles.Admin)]
    public class MessageAdminController : Controller
    {
        private readonly ContactMessageRepository _messageRepository;
        private readonly AdminNotificationService _adminNotifier;
        private readonly IMapper _mapper;

        public MessageAdminController(ContactMessageRepository messageRepository, AdminNotificationService adminNotifier, IMapper mapper)
        {
            _messageRepository = messageRepository;
            _adminNotifier = adminNotifier;
            _mapper = mapper;
        }

        // filter: null = tümü, "okunmamis", "okunmus"
        public async Task<IActionResult> Index(string? filter)
        {
            bool? isRead = filter switch { "okunmamis" => false, "okunmus" => true, _ => null };
            ViewBag.Filter = isRead == null ? null : filter;
            var list = await _messageRepository.GetListAsync(isRead);
            return View(_mapper.Map<List<ContactMessageModel>>(list));
        }

        // Mesaj detayı; açılan mesaj otomatik olarak okundu sayılır.
        public async Task<IActionResult> Detail(int id)
        {
            var message = await _messageRepository.GetByIdAsync(id);
            if (message == null) return NotFound();
            if (!message.IsRead)
            {
                message.IsRead = true;
                message.ReadAt = DateTime.Now;
                await _messageRepository.UpdateAsync(message);
                await _adminNotifier.PushStatsAsync();
            }
            return View(_mapper.Map<ContactMessageModel>(message));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetRead(int id, bool isRead)
        {
            var message = await _messageRepository.GetByIdAsync(id);
            if (message == null) return Json(new ResultModel { Status = false, Message = "Mesaj bulunamadı!" });
            message.IsRead = isRead;
            message.ReadAt = isRead ? DateTime.Now : null;
            await _messageRepository.UpdateAsync(message);
            await _adminNotifier.PushStatsAsync();
            return Json(new ResultModel { Status = true, Message = isRead ? "Mesaj okundu olarak işaretlendi." : "Mesaj okunmadı olarak işaretlendi.", Data = new { isRead } });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _messageRepository.AnyAsync(m => m.Id == id))
                return Json(new ResultModel { Status = false, Message = "Mesaj bulunamadı!" });
            await _messageRepository.DeleteAsync(id);
            await _adminNotifier.PushStatsAsync("Bir iletişim mesajı silindi.");
            return Json(new ResultModel { Status = true, Message = "Mesaj silindi." });
        }
    }
}
