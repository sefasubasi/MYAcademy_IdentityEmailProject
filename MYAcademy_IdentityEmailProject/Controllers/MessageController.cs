using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace MYAcademy_IdentityEmailProject.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize]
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

            if (user == null)
                return Unauthorized();

            var values = await _context.Messages
                .Where(x => x.SenderEmail == user.Email
                            && !x.IsDeletedBySender
                            && !x.IsDraft)
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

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
        [Authorize]
        public async Task<IActionResult> Detail(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("SignIn", "Login");

            var message = await _context.Messages.FirstOrDefaultAsync(x =>
                x.MessageId == id &&
                (x.ReceiverEmail == user.Email || x.SenderEmail == user.Email));

            if (message == null)
                return NotFound();

            // Mesaj sadece alıcı tarafından açıldığında okunmuş olarak işaretlenir.
            if (message.ReceiverEmail == user.Email && !message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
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

            var message = await _context.Messages.FirstOrDefaultAsync(x =>
                x.MessageId == id &&
                (
                    (x.SenderEmail == user.Email && x.IsDeletedBySender) ||
                    (x.ReceiverEmail == user.Email && x.IsDeletedByReceiver)
                ));

            if (message == null)
                return NotFound();

            if (message.SenderEmail == user.Email)
                message.IsDeletedBySender = false;

            if (message.ReceiverEmail == user.Email)
                message.IsDeletedByReceiver = false;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Trash));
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EmptyTrash()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("SignIn", "Login");

            var deletedMessages = await _context.Messages
                .Where(x =>
                    (x.SenderEmail == user.Email && x.IsDeletedBySender) ||
                    (x.ReceiverEmail == user.Email && x.IsDeletedByReceiver))
                .ToListAsync();

            _context.Messages.RemoveRange(deletedMessages);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Trash));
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
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> CategoryMessages(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var category = await _context.Categories
                .FirstOrDefaultAsync(x => x.CategoryId == id);

            if (category == null)
                return NotFound();

            var values = await _context.Messages
                .Where(x =>
                    x.ReceiverEmail == user.Email &&
                    x.CategoryId == id &&
                    !x.IsDeletedByReceiver &&
                    !x.IsDraft)
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            ViewBag.CategoryName = category.CategoryName;

            return View("Inbox", values);
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("SignIn", "Login");

            var inboxQuery = _context.Messages.Where(x =>
                x.ReceiverEmail == user.Email &&
                !x.IsDeletedByReceiver &&
                !x.IsDraft);

            var sentQuery = _context.Messages.Where(x =>
                x.SenderEmail == user.Email &&
                !x.IsDeletedBySender &&
                !x.IsDraft);

            var draftQuery = _context.Messages.Where(x =>
                x.SenderEmail == user.Email &&
                x.IsDraft &&
                !x.IsDeletedBySender);

            var favoriteQuery = _context.Messages.Where(x =>
                x.IsFavorite &&
                (
                    (x.SenderEmail == user.Email && !x.IsDeletedBySender) ||
                    (x.ReceiverEmail == user.Email && !x.IsDeletedByReceiver)
                ) &&
                !x.IsDraft);

            var trashQuery = _context.Messages.Where(x =>
                (x.SenderEmail == user.Email && x.IsDeletedBySender) ||
                (x.ReceiverEmail == user.Email && x.IsDeletedByReceiver));

            ViewBag.InboxCount = await inboxQuery.CountAsync();
            ViewBag.SentCount = await sentQuery.CountAsync();
            ViewBag.DraftCount = await draftQuery.CountAsync();
            ViewBag.UnreadCount = await inboxQuery.CountAsync(x => !x.IsRead);
            ViewBag.FavoriteCount = await favoriteQuery.CountAsync();
            ViewBag.TrashCount = await trashQuery.CountAsync();

            ViewBag.ReadCount = await inboxQuery.CountAsync(x => x.IsRead);
            var categoryStats = await inboxQuery
            .GroupBy(x => x.Category.CategoryName)
            .Select(g => new
            {
                CategoryName = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

            ViewBag.CategoryLabels = categoryStats.Select(x => x.CategoryName).ToList();
            ViewBag.CategoryCounts = categoryStats.Select(x => x.Count).ToList();

            var recentMessages = await inboxQuery
                .OrderByDescending(x => x.SendDate)
                .Take(5)
                .ToListAsync();

            return View(recentMessages);
        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleReadStatus(List<int> ids, bool isRead)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var messages = await _context.Messages
                .Where(x =>
                    ids.Contains(x.MessageId) &&
                    x.ReceiverEmail == user.Email &&
                    !x.IsDeletedByReceiver &&
                    !x.IsDraft)
                .ToListAsync();

            foreach (var message in messages)
            {
                message.IsRead = isRead;
            }

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                count = messages.Count,
                isRead = isRead
            });
        }
    }
}
