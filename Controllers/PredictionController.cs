using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetRH.Models;

namespace ProjetRH.Controllers
{
    public class PredictionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PredictionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Prediction
        public async Task<IActionResult> Index()
        {
            var predictions = await _context.Predictions.Include(p => p.Employe).ToListAsync();
            return View(predictions);
        }

        // GET: Prediction/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var prediction = await _context.Predictions
                .Include(p => p.Employe)
                .FirstOrDefaultAsync(m => m.PredictionId == id);
            
            if (prediction == null) return NotFound();

            return View(prediction);
        }

        // GET: Prediction/Create
        public IActionResult Create()
        {
            ViewBag.Employes = _context.Employes.ToList();
            return View();
        }

        // POST: Prediction/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Prediction prediction)
        {
            if (ModelState.IsValid)
            {
                _context.Add(prediction);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Employes = _context.Employes.ToList();
            return View(prediction);
        }

        // Méthode pour générer une prédiction (intégration future avec ML)
        public async Task<IActionResult> GeneratePrediction(int employeId)
        {
            // Logique d'analyse prédictive à intégrer ici
            // Exemple : appel à un modèle ML pour calculer le risque
            
            var prediction = new Prediction
            {
                EmployeId = employeId,
                DatePrediction = DateTime.Now,
                TypeRisque = "Risque de départ",
                Probabilite = 0.65f, // Exemple
                Facteurs = "Baisse de performance, augmentation absences",
                Recommandations = "Entretien individuel recommandé"
            };

            _context.Add(prediction);
            await _context.SaveChangesAsync();
            
            return RedirectToAction(nameof(Index));
        }

        private bool PredictionExists(int id)
        {
            return _context.Predictions.Any(e => e.PredictionId == id);
        }
    }
}
