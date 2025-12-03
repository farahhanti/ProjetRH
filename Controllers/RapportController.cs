using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetRH.Models;

namespace ProjetRH.Controllers
{
    public class RapportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RapportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Rapport
        public async Task<IActionResult> Index()
        {
            return View(await _context.Rapports.ToListAsync());
        }

        // GET: Rapport/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var rapport = await _context.Rapports
                .FirstOrDefaultAsync(m => m.RapportId == id);
            
            if (rapport == null) return NotFound();

            return View(rapport);
        }

        // GET: Rapport/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Rapport/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Rapport rapport)
        {
            if (ModelState.IsValid)
            {
                rapport.DateGeneration = DateTime.Now;
                _context.Add(rapport);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(rapport);
        }

        // Générer un rapport automatique
        public async Task<IActionResult> GenererRapport(string type, string periode)
        {
            var rapport = new Rapport
            {
                Titre = $"Rapport {type} - {periode}",
                Type = type,
                DateGeneration = DateTime.Now,
                Periode = periode,
                Contenu = "Contenu du rapport généré automatiquement...",
                Format = "PDF"
            };

            _context.Add(rapport);
            await _context.SaveChangesAsync();
            
            return RedirectToAction(nameof(Index));
        }

        private bool RapportExists(int id)
        {
            return _context.Rapports.Any(e => e.RapportId == id);
        }
    }
}

