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
    // Yorum gönderme (üye). Yorumlar yönetici onayından sonra yayınlanır.
    [Authorize]
    public class CommentController : Controller
    {
        private readonly CommentRepository _commentRepository;
        private readonly ListingRepository _listingRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly AdminNotificationService _adminNotifier;

        public CommentController(CommentRepository commentRepository, ListingRepository listingRepository, UserManager<AppUser> userManager,
            IMapper mapper, AdminNotificationService adminNotifier)
        {
            _commentRepository = commentRepository;
            _listingRepository = listingRepository;
            _userManager = userManager;
            _mapper = mapper;
            _adminNotifier = adminNotifier;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CommentModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new ResultModel { Status = false, Message = string.Join("<br>", errors) });
            }
            var listing = await _listingRepository.GetByIdAsync(model.ListingId);
            if (listing == null || listing.Status == ListingStatus.Pasif)
                return Json(new ResultModel { Status = false, Message = "İlan bulunamadı!" });

            var comment = _mapper.Map<Comment>(model);
            comment.Content = model.Content.Trim();
            comment.AppUserId = _userManager.GetUserId(User)!;
            comment.Status = CommentStatus.Beklemede;
            await _commentRepository.AddAsync(comment);

            var user = await _userManager.GetUserAsync(User);
            await _adminNotifier.NotifyAsync("Yeni yorum", $"{user?.FullName}: {listing.ListingNo} ilanına yorum yaptı.", "/CommentAdmin/Index", "fa-comment", "success");

            return Json(new ResultModel
            {
                Status = true,
                Message = "Yorumunuz alındı. Yönetici onayından sonra yayınlanacaktır.",
                Data = new { content = comment.Content, fullName = user?.FullName, date = comment.Created.ToString("dd.MM.yyyy HH:mm") }
            });
        }
    }
}
