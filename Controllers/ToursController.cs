using Microsoft.AspNetCore.Mvc;
using Lab1Web.Data;
using Lab1Web.Models;
using System.Linq;

namespace Lab1Web.Controllers
{
    public class ToursController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ToursController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tours
        public IActionResult Index()
        {
            var tours = _context.Tours.ToList();
            return View(tours);
        }

        // GET: Tours/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var tour = _context.Tours.FirstOrDefault(t => t.Id == id);
            if (tour == null) return NotFound();

            return View(tour);
        }

        // GET: Tours/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tours/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,Country,City,StartDate,EndDate,AvailableSeats,Price,Description")] Tour tour)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tour);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(tour);
        }

        // GET: Tours/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var tour = _context.Tours.Find(id);
            if (tour == null) return NotFound();

            return View(tour);
        }

        // POST: Tours/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("Id,Name,Country,City,StartDate,EndDate,AvailableSeats,Price,Description")] Tour tour)
        {
            if (id != tour.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(tour);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(tour);
        }

        // GET: Tours/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var tour = _context.Tours.FirstOrDefault(t => t.Id == id);
            if (tour == null) return NotFound();

            return View(tour);
        }

        // POST: Tours/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var tour = _context.Tours.Find(id);
            if (tour != null)
            {
                _context.Tours.Remove(tour);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
