using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projet.Data;

namespace Projet.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
                return RedirectToAction("Index", "AdminLogin");

            var candidats = _context.Candidats
                .Include(c => c.Job)
                .Where(c => c.Statut == "Beklemede") // filtrer seulement les candidats en attente
                .ToList();

            return View(candidats);
        }

        public IActionResult Recruter(int id)
        {
            var candidat = _context.Candidats.Find(id);
            if (candidat != null)
            {
                candidat.Statut = "Alındı";
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Rejeter le candidat (GET)
        public IActionResult Rejeter(int id)
        {
            var candidat = _context.Candidats.Find(id);
            if (candidat != null)
            {
                candidat.Statut = "Reddedildi";
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

    }
}
