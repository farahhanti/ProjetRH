using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetRH.Models;

namespace ProjetRH.Controllers
{
    public class PerformanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PerformanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Performance
        public async Task<IActionResult> Index()
        {
            var performances = await _context.Performances.Include(p => p.Employe).ToListAsync();
            return View(performances);
        }

        // GET: Performance/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var performance = await _context.Performances
                .Include(p => p.Employe)
                .FirstOrDefaultAsync(m => m.PerformanceId == id);
            
            if (performance == null) return NotFound();

            return View(performance);
        }

        // GET: Performance/Create
        public IActionResult Create()
        {
            ViewBag.Employes = _context.Employes.ToList();
            return View();
        }

        // POST: Performance/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Performance performance)
        {
            if (ModelState.IsValid)
            {
                _context.Add(performance);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Employes = _context.Employes.ToList();
            return View(performance);
        }

        // GET: Performance/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var performance = await _context.Performances.FindAsync(id);
            if (performance == null) return NotFound();

            ViewBag.Employes = _context.Employes.ToList();
            return View(performance);
        }

        // POST: Performance/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Performance performance)
        {
            if (id != performance.PerformanceId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(performance);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PerformanceExists(performance.PerformanceId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Employes = _context.Employes.ToList();
            return View(performance);
        }

        // GET: Performance/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var performance = await _context.Performances
                .Include(p => p.Employe)
                .FirstOrDefaultAsync(m => m.PerformanceId == id);
            
            if (performance == null) return NotFound();

            return View(performance);
        }

        // POST: Performance/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var performance = await _context.Performances.FindAsync(id);
            if (performance != null)
            {
                _context.Performances.Remove(performance);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PerformanceExists(int id)
        {
            return _context.Performances.Any(e => e.PerformanceId == id);
        }
    }
}
