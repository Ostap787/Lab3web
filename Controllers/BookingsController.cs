using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Lab1Web.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Lab1Web.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var bookings = _context.Bookings
                .Include(b => b.Client)
                .Include(b => b.Tour);
            return View(await bookings.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewBag.Clients = new SelectList(_context.Clients, "Id", "FirstName");
            ViewBag.Tours = new SelectList(_context.Tours, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (ModelState.IsValid)
            {
                _context.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Clients = new SelectList(_context.Clients, "Id", "FirstName", booking.ClientId);
            ViewBag.Tours = new SelectList(_context.Tours, "Id", "Name", booking.TourId);
            return View(booking);
        }
    }
}
