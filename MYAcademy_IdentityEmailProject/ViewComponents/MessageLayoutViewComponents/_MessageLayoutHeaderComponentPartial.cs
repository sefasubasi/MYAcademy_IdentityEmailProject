
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;

namespace MYAcademy_IdentityEmailProject.ViewComponents.MessageLayoutViewComponents
{
    [ViewComponent(Name = "_MessageLayoutHeaderComponentPartial")]
    public class MessageLayoutHeaderComponentPartial : ViewComponent
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageLayoutHeaderComponentPartial(
            EmailContext context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);

            if (user == null)
            {
                ViewBag.Notifications = new List<Message>();
                ViewBag.UnreadCount = 0;
                return View();
            }

            // Yalnızca okunmamış gelen mesajlar
            ViewBag.Notifications = await _context.Messages
                .Where(x =>
                    x.ReceiverEmail == user.Email &&
                    !x.IsDeletedByReceiver &&
                    !x.IsDraft &&
                    !x.IsRead)
                .OrderByDescending(x => x.SendDate)
                .Take(5)
                .ToListAsync();

            // Okunmamış mesaj sayısı
            ViewBag.UnreadCount = await _context.Messages
                .CountAsync(x =>
                    x.ReceiverEmail == user.Email &&
                    !x.IsDeletedByReceiver &&
                    !x.IsDraft &&
                    !x.IsRead);

            return View();
        }
    }
}
