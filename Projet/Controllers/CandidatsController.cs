using Microsoft.AspNetCore.Mvc;
using Projet.Data;
using Projet.Models;
using System;
using System.IO;

namespace Projet.Controllers
{
    public class CandidatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CandidatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET : Afficher le formulaire de candidature pour un job
        public IActionResult Create(int? jobId)
        {
            if (jobId == null)
                return BadRequest("Job non spécifié.");

            var job = _context.Jobs.Find(jobId);
            if (job == null)
                return NotFound("Job introuvable.");

            ViewBag.JobId = job.Id;
            ViewBag.JobNom = job.Nom;

            var candidat = new Candidat();
            return View(candidat);
        }

        // POST : Envoyer la candidature et uploader le CV
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Candidat candidat)
        {
            if (!ModelState.IsValid)
                return View(candidat);

            // Vérifier que le job existe
            var job = _context.Jobs.Find(candidat.JobId);
            if (job == null)
            {
                ModelState.AddModelError("", "Seçilen iş mevcut değil.");
                return View(candidat);
            }

            // Récupère le fichier uploadé
            var CVFile = Request.Form.Files["CVFile"];
            if (CVFile != null && CVFile.Length > 0)
            {
                var extension = Path.GetExtension(CVFile.FileName).ToLower();
                if (extension != ".pdf")
                {
                    ModelState.AddModelError("CVFile", "CV PDF dosyası olmalıdır.");
                    return View(candidat);
                }

                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                var safeName = $"{candidat.Nom}_{candidat.Prenom}_{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploads, safeName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    CVFile.CopyTo(stream);
                }

                candidat.CVUrl = "/uploads/" + safeName;
            }

            candidat.DateCreation = DateTime.Now;

            _context.Candidats.Add(candidat);
            _context.SaveChanges();

            // Redirection vers la page du job après succès
            return RedirectToAction("Dashboard", "Jobs", new { id = candidat.JobId });
        }
    }
}
