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

        public MessageController(EmailContext context, UserManager<AppUser> userManager)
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
        [Authorize]
        public IActionResult CreateMessage()
        {
            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName");
            return View(new Message());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMessage(Message message)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            message.SenderEmail = user.Email!;
            message.SendDate = DateTime.Now;
            message.IsRead = false;
            message.IsFavorite = false;
            message.IsDraft = false;
            message.IsDeletedBySender = false;
            message.IsDeletedByReceiver = false;

            ModelState.Remove("SenderEmail");
            ModelState.Remove("Category");

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(
                    _context.Categories.ToList(),
                    "CategoryId",
                    "CategoryName");

                return View(message);
            }

            // Taslak düzenlenerek gönderiliyorsa mevcut kaydı güncelle.
            if (message.MessageId > 0)
            {
                var existingDraft = await _context.Messages.FirstOrDefaultAsync(x =>
                    x.MessageId == message.MessageId &&
                    x.SenderEmail == user.Email &&
                    x.IsDraft);

                if (existingDraft == null)
                    return NotFound();

                existingDraft.ReceiverEmail = message.ReceiverEmail;
                existingDraft.Subject = message.Subject;
                existingDraft.MessageDetail = message.MessageDetail;
                existingDraft.CategoryId = message.CategoryId;
                existingDraft.SendDate = DateTime.Now;
                existingDraft.IsDraft = false;
                existingDraft.IsRead = false;
                existingDraft.IsDeletedBySender = false;
                existingDraft.IsDeletedByReceiver = false;
            }
            else
            {
                _context.Messages.Add(message);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("SendBox");
        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveDraft(Message message)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            message.SenderEmail = user.Email!;
            message.SendDate = DateTime.Now;
            message.IsRead = false;
            message.IsFavorite = false;
            message.IsDraft = true;
            message.IsDeletedBySender = false;
            message.IsDeletedByReceiver = false;

            ModelState.Remove(nameof(Message.SenderEmail));
            ModelState.Remove(nameof(Message.Category));

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return RedirectToAction("Drafts");
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Reply(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var message = await _context.Messages
                .FirstOrDefaultAsync(x =>
                    x.MessageId == id &&
                    x.ReceiverEmail == user.Email);

            if (message == null)
                return NotFound();

            var replyMessage = new Message
            {
                ReceiverEmail = message.SenderEmail,
                Subject = message.Subject.StartsWith("Re:", StringComparison.OrdinalIgnoreCase)
                    ? message.Subject
                    : "Re: " + message.Subject,
                MessageDetail = ""
            };

            ViewBag.Categories = new SelectList(
                _context.Categories.ToList(),
                "CategoryId",
                "CategoryName");

            return View("CreateMessage", replyMessage);
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Forward(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var message = await _context.Messages
                .FirstOrDefaultAsync(x =>
                    x.MessageId == id &&
                    (x.ReceiverEmail == user.Email || x.SenderEmail == user.Email));

            if (message == null)
                return NotFound();

            var forwardMessage = new Message
            {
                ReceiverEmail = "",
                Subject = message.Subject.StartsWith("Fwd:", StringComparison.OrdinalIgnoreCase)
                    ? message.Subject
                    : "Fwd: " + message.Subject,
                MessageDetail = $"\n\n---------- İletilen Mesaj ----------\n" +
                               $"Gönderen: {message.SenderEmail}\n" +
                               $"Tarih: {message.SendDate:dd.MM.yyyy HH:mm}\n" +
                               $"Konu: {message.Subject}\n\n" +
                               $"{message.MessageDetail}"
            };

            ViewBag.Categories = new SelectList(
                _context.Categories.ToList(),
                "CategoryId",
                "CategoryName");

            return View("CreateMessage", forwardMessage);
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
        [Authorize]
        public async Task<IActionResult> Drafts()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var drafts = await _context.Messages
                .Where(x => x.SenderEmail == user.Email
                            && x.IsDraft
                            && !x.IsDeletedBySender)
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            return View(drafts);
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> EditDraft(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var draft = await _context.Messages
                .FirstOrDefaultAsync(x => x.MessageId == id
                                         && x.SenderEmail == user.Email
                                         && x.IsDraft);

            if (draft == null)
                return NotFound();

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "CategoryName");

            return View("CreateMessage", draft);
        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateDraft(Message message)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var draft = await _context.Messages
                .FirstOrDefaultAsync(x => x.MessageId == message.MessageId
                                         && x.SenderEmail == user.Email
                                         && x.IsDraft);

            if (draft == null)
                return NotFound();

            draft.ReceiverEmail = message.ReceiverEmail;
            draft.Subject = message.Subject;
            draft.MessageDetail = message.MessageDetail;
            draft.CategoryId = message.CategoryId;
            draft.SendDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction("Drafts");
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDraft(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var draft = await _context.Messages.FirstOrDefaultAsync(x =>
                x.MessageId == id && x.SenderEmail == user.Email && x.IsDraft && !x.IsDeletedBySender);

            if (draft == null)
                return NotFound();

            draft.IsDeletedBySender = true;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Drafts));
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

            bool deletedBySender = message.SenderEmail == user.Email && message.IsDeletedBySender;
            bool deletedByReceiver = message.ReceiverEmail == user.Email && message.IsDeletedByReceiver;

            if (deletedBySender || deletedByReceiver)
            {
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

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ToggleFavorite(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var message = await _context.Messages
                .FirstOrDefaultAsync(x =>
                    x.MessageId == id &&
                    (x.SenderEmail == user.Email || x.ReceiverEmail == user.Email));

            if (message == null)
                return NotFound();

            message.IsFavorite = !message.IsFavorite;

            await _context.SaveChangesAsync();

            return Ok(new { isFavorite = message.IsFavorite });
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> StarredMessages()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var values = await _context.Messages
                .Where(x =>
                    x.IsFavorite &&
                    (
                        (x.SenderEmail == user.Email && !x.IsDeletedBySender) ||
                        (x.ReceiverEmail == user.Email && !x.IsDeletedByReceiver)
                    ))
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            return View(values);
        }

    }
}
