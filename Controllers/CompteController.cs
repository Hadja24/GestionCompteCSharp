using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using BanqueApp.Interfaces;
using BanqueApp.ViewModels;

namespace BanqueApp.Controllers
{
    public class CompteController : Controller
    {
        private readonly ICompteService _compteService;
        private readonly ITransactionService _txService;
        private readonly IStatService _statService;
        private readonly ICompteRepository _compteRepo;

        public CompteController(ICompteService cs, ITransactionService ts, IStatService ss, ICompteRepository repo)
        {
            _compteService = cs;
            _txService = ts;
            _statService = ss;
            _compteRepo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Details(string? numero, string? filterType, int page = 1)
        {
            await _compteRepo.SeedIfEmptyAsync();

            // If no numero provided, show only the input form
            if (string.IsNullOrWhiteSpace(numero))
            {
                return View((CompteDetailsViewModel?)null);
            }

            // Normalize page
            if (page < 1) page = 1;

            var compte = await _compteService.GetByNumeroAsync(numero);
            if (compte == null)
            {
                ModelState.AddModelError("", "Compte introuvable.");
                return View((CompteDetailsViewModel?)null);
            }

            const int pageSize = 5;
            var paged = await _txService.GetPagedAsync(numero, filterType, page, pageSize);
            var stats = await _statService.GetStatsForCompteAsync(numero);

            var vm = new CompteDetailsViewModel
            {
                Compte = compte,
                TransactionsPaged = paged,
                FilterType = filterType
            };

            ViewBag.TotalDepots = stats.totalDepots;
            ViewBag.TotalRetraits = stats.totalRetraits;
            ViewBag.NbTrans = stats.nbTrans;
            ViewBag.Derniere = stats.derniere;

            return View("CompteInfos", vm);
        }

        [HttpPost]
        [ActionName("Details")]
        [ValidateAntiForgeryToken]
        public IActionResult PostDetails([FromForm] string numero, [FromForm] string? filterType, [FromForm] int page = 1)
        {
            if (string.IsNullOrWhiteSpace(numero))
            {
                ModelState.AddModelError("", "Veuillez saisir un numéro de compte.");
                return View("Details", (CompteDetailsViewModel?)null);
            }

            // PRG pattern: redirect to GET with parameters so the browser shows the result URL
            return RedirectToAction("Details", new { numero = numero, filterType = filterType, page = page });
        }
    }
}
