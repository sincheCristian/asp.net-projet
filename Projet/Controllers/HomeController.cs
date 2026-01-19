using Microsoft.AspNetCore.Mvc;
using Projet.Data;
using Projet.Models;
using System.Diagnostics;

namespace Projet.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var jobs = _context.Jobs.ToList();
            return View(jobs);
        }

        // Page Privacy (optionnel)
        public IActionResult Privacy()
        {
            return View();
        }

        // Page Details d'un job
        public IActionResult Details(int id)
        {
            var job = _context.Jobs.FirstOrDefault(j => j.Id == id);
            if (job == null)
                return NotFound();

            return View(job);
        }

        // ---- 🔍 Vérification de candidature ----
        [HttpGet]
        public IActionResult Check()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Check(string Nom, string Prenom, DateTime DateNaissance)
        {
            var candidat = _context.Candidats
                .FirstOrDefault(c =>
                    c.Nom == Nom &&
                    c.Prenom == Prenom &&
                    c.DateNaissance == DateNaissance.Date
                );

            if (candidat == null)
            {
                TempData["Result"] = "⚠️ Başvuru bulunamadı. Lütfen bilgilerinizi kontrol edin.";
                return RedirectToAction("Check");
            }

            // On récupère le nom du job
            var job = _context.Jobs.FirstOrDefault(j => j.Id == candidat.JobId);
            string jobName = job != null ? job.Nom : "Bilinmeyen pozisyon";

            string message = "";

            // ---- 🟦 BEKLEMEDE ----
            if (candidat.Statut == "Beklemede")
            {
                message =
                    $"<span style='color:#003f8b; font-weight:bold;'>📌 Başvurunuz bulunmuştur.</span><br>" +
                    $"İşveren henüz bir karar vermedi.<br>" +
                    $"Başvurduğunuz pozisyon: <b>{jobName}</b>";
            }

            // ---- 🟩 ALINDI ----
            else if (candidat.Statut == "Alındı")
            {
                message =
                    $"<span style='color:#28a745; font-weight:bold;'>🎉 Tebrikler Sayın {candidat.Nom} {candidat.Prenom}!</span><br>" +
                    $"<b>{jobName}</b> pozisyonu için seçildiniz.<br>" +
                    $"Mülakatınızı tamamlamak için en kısa sürede ofisimize geliniz.";
            }

            // ---- 🟥 REDDEDİLDİ ----
            else if (candidat.Statut == "Reddedildi")
            {
                message =
                    $"<span style='color:#b30000; font-weight:bold;'>❌ Sayın {candidat.Nom} {candidat.Prenom},</span><br>" +
                    $"Şirketimize göstermiş olduğunuz ilgi için teşekkür ederiz.<br>" +
                    $"Ancak <b>{jobName}</b> pozisyonu için seçilmediniz.";
            }

            // Message final
            TempData["Result"] = message;

            return RedirectToAction("Check");
        }


        // Page d'erreur
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
