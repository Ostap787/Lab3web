using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab1Web.Helpers;
using Lab1Web.Models;

namespace Lab1Web.Controllers
{
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ClientsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.Clients.ToListAsync());

        public IActionResult Create()
        {
            var draft = HttpContext.Session.GetObject<Client>(SessionKeys.ClientCreateDraft);
            return View(draft ?? new Client());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveDraft(Client client)
        {
            // Зберігаємо чернетку в сесії
            HttpContext.Session.SetObject(SessionKeys.ClientCreateDraft, client);
            TempData["Message"] = "Чернетка збережена в сесії.";
            return RedirectToAction(nameof(Create));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CommitCreate(Client client)
        {
            // commit в базу лише після натискання "Commit"
            if (!ModelState.IsValid) return View("Create", client);

            _context.Add(client);
            await _context.SaveChangesAsync();

            HttpContext.Session.RemoveKey(SessionKeys.ClientCreateDraft);
            TempData["Message"] = "Клієнта збережено у базі.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return NotFound();

            // Положити у сесію для редагування
            HttpContext.Session.SetObject(SessionKeys.ClientEdit, client);
            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEditDraft(Client client)
        {
            HttpContext.Session.SetObject(SessionKeys.ClientEdit, client);
            TempData["Message"] = "Проміжні зміни збережено у сесії.";
            return RedirectToAction("Edit", new { id = client.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CommitEdit(int id)
        {
            var sessionClient = HttpContext.Session.GetObject<Client>(SessionKeys.ClientEdit);
            if (sessionClient == null) return BadRequest("Немає змін у сесії.");

            if (id != sessionClient.Id) return BadRequest("Id mismatch.");

            if (!TryValidateModel(sessionClient)) return View("Edit", sessionClient);

            _context.Update(sessionClient);
            await _context.SaveChangesAsync();

            HttpContext.Session.RemoveKey(SessionKeys.ClientEdit);
            TempData["Message"] = "Зміни збережено у базі.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult CancelEdit()
        {
            HttpContext.Session.RemoveKey(SessionKeys.ClientEdit);
            TempData["Message"] = "Редагування скасовано.";
            return RedirectToAction(nameof(Index));
        }

        // Details/Delete (звичайні)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return NotFound();
            return View(client);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return NotFound();
            return View(client);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client != null)
            {
                _context.Clients.Remove(client);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
