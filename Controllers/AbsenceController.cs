using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetRH.Models;



namespace ProjetRH.Controllers
{
    public class AbsenceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AbsenceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Absence
        public async Task<IActionResult> Index()
        {
            var absences = await _context.Absences.Include(a => a.Employe).ToListAsync();
            return View(absences);
        }

        // GET: Absence/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var absence = await _context.Absences
                .Include(a => a.Employe)
                .FirstOrDefaultAsync(m => m.AbsenceId == id);
            
            if (absence == null) return NotFound();

            return View(absence);
        }

        // GET: Absence/Create
        public IActionResult Create()
        {
            ViewBag.Employes = _context.Employes.ToList();
            return View();
        }

        // POST: Absence/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Absence absence)
        {
            if (ModelState.IsValid)
            {
                _context.Add(absence);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Employes = _context.Employes.ToList();
            return View(absence);
        }

        // GET: Absence/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var absence = await _context.Absences.FindAsync(id);
            if (absence == null) return NotFound();

            ViewBag.Employes = _context.Employes.ToList();
            return View(absence);
        }

        // POST: Absence/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Absence absence)
        {
            if (id != absence.AbsenceId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(absence);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AbsenceExists(absence.AbsenceId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Employes = _context.Employes.ToList();
            return View(absence);
        }

        // GET: Absence/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var absence = await _context.Absences
                .Include(a => a.Employe)
                .FirstOrDefaultAsync(m => m.AbsenceId == id);
            
            if (absence == null) return NotFound();

            return View(absence);
        }

        // POST: Absence/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var absence = await _context.Absences.FindAsync(id);
            if (absence != null)
            {
                _context.Absences.Remove(absence);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool AbsenceExists(int id)
        {
            return _context.Absences.Any(e => e.AbsenceId == id);
        }
    }
}
