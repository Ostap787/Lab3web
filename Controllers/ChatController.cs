using Microsoft.AspNetCore.Mvc;
using Lab1Web.Data;
using Lab1Web.Models;

namespace Lab1Web.Controllers
{
    public class ChatController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ChatController> _logger;

        public ChatController(ApplicationDbContext db, IWebHostEnvironment env, ILogger<ChatController> logger)
        {
            _db = db;
            _env = env;
            _logger = logger;
        }

        // Chat UI
        public IActionResult Index(string? user)
        {
            // Просто віддаємо view; передаємо user (можна передати список клієнтів)
            ViewBag.User = user;
            ViewBag.Clients = _db.Clients.ToList();
            return View();
        }

        // HTTP endpoint для завантаження файлів (зображень)
        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file");

            var uploads = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

            // зробимо унікальне ім'я
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(uploads, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var url = Url.Content($"~/uploads/{fileName}");
            return Ok(new { url });
        }

        // Завантажити останні N повідомлень (для ініціалізації)
        public IActionResult RecentMessages(int count = 50)
        {
            var msgs = _db.Messages
                .OrderByDescending(m => m.SentAt)
                .Take(count)
                .OrderBy(m => m.SentAt)
                .Select(m => new {
                    m.Sender, m.Receiver, m.Text, m.FileUrl, SentAt = m.SentAt.ToString("s")
                })
                .ToList();

            return Json(msgs);
        }
    }
}
