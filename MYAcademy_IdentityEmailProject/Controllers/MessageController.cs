using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace MYAcademy_IdentityEmailProject.Controllers
{
    //[Authorize]
    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageController(EmailContext context,UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        //[Authorize]
        public async Task<IActionResult> Inbox()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("SignIn", "Login");

            var values = _context.Messages
                .Where(x => x.ReceiverEmail == user.Email && !x.IsDeletedByReceiver)
                .OrderByDescending(x => x.SendDate)
                .ToList();

            return View(values);
        }
        [HttpGet]
        public IActionResult CreateMessage()
        {
            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName");
            return View();
        }
        [HttpPost]
        public IActionResult CreateMessage(Message message)
        {
            return RedirectToAction("Sendbox");
        }
        [Authorize]
        public async Task<IActionResult> SendBox()
        {
            var user = await _userManager.GetUserAsync(User);
            var values = _context.Messages
            .Where(x => x.SenderEmail == user.Email && !x.IsDeletedBySender)
            .OrderByDescending(x => x.SendDate)
            .ToList();
            return View(values);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("SignIn", "Login");

            var message = _context.Messages.FirstOrDefault(x =>
                x.MessageId == id &&
                (x.ReceiverEmail == user.Email || x.SenderEmail == user.Email));

            if (message == null)
                return NotFound();

            if (message.ReceiverEmail == user.Email && !message.IsRead)
            {
                message.IsRead = true;
                _context.SaveChanges();
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("Detail", message);
            }

            return View(message);
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteMessage(List<int> ids, int? id, string? returnUrl)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            ids ??= new List<int>();

            if (id.HasValue)
                ids.Add(id.Value);

            if (ids.Count == 0)
                return BadRequest();

            var messages = await _context.Messages
                .Where(x => ids.Contains(x.MessageId) &&
                    (x.SenderEmail == user.Email || x.ReceiverEmail == user.Email))
                .ToListAsync();

            foreach (var message in messages)
            {
                if (message.ReceiverEmail == user.Email)
                {
                    message.IsDeletedByReceiver = true;
                }
                else if (message.SenderEmail == user.Email)
                {
                    message.IsDeletedBySender = true;
                }
            }

            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Ok();

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Inbox");
        }
        [Authorize]
        public async Task<IActionResult> Trash()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("SignIn", "Login");

            var values = _context.Messages
                .Where(x =>
                    (x.SenderEmail == user.Email && x.IsDeletedBySender) ||
                    (x.ReceiverEmail == user.Email && x.IsDeletedByReceiver))
                .OrderByDescending(x => x.SendDate)
                .ToList();

            return View(values);
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> RestoreMessage(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var message = await _context.Messages
                .FirstOrDefaultAsync(x => x.MessageId == id &&
                    ((x.SenderEmail == user.Email && x.IsDeletedBySender) ||
                     (x.ReceiverEmail == user.Email && x.IsDeletedByReceiver)));

            if (message == null)
                return NotFound();

            if (message.SenderEmail == user.Email)
                message.IsDeletedBySender = false;

            else if (message.ReceiverEmail == user.Email)
                message.IsDeletedByReceiver = false;

            await _context.SaveChangesAsync();

            return RedirectToAction("Trash");
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PermanentDeleteMessage(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var message = await _context.Messages
                .FirstOrDefaultAsync(x => x.MessageId == id &&
                    ((x.SenderEmail == user.Email && x.IsDeletedBySender) ||
                     (x.ReceiverEmail == user.Email && x.IsDeletedByReceiver)));

            if (message == null)
                return NotFound();

            // Kullanıcının kendi silme durumunu kontrol et
            bool deletedBySender = message.SenderEmail == user.Email && message.IsDeletedBySender;
            bool deletedByReceiver = message.ReceiverEmail == user.Email && message.IsDeletedByReceiver;

            if (deletedBySender || deletedByReceiver)
            {
                // Eğer diğer kullanıcı da mesajı silmişse,
                // artık veritabanından tamamen kaldırılabilir.
                if ((message.IsDeletedBySender && message.IsDeletedByReceiver) ||
                    (message.SenderEmail == user.Email && message.IsDeletedByReceiver) ||
                    (message.ReceiverEmail == user.Email && message.IsDeletedBySender))
                {
                    _context.Messages.Remove(message);
                }
                else
                {
                    // Sadece kendi silme durumunu sıfırlamak değil,
                    // bu durumda mesajı tamamen silme mantığına geçiyoruz.
                    _context.Messages.Remove(message);
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Trash");
        }

    }
}
