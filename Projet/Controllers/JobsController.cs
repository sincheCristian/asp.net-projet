using Microsoft.AspNetCore.Mvc;
using Projet.Data;
using Projet.Models;
using System.Linq;

namespace Projet.Controllers
{
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Jobs/Dashboard
        public IActionResult Dashboard()
        {
            var jobs = _context.Jobs.ToList();
            return View(jobs);
        }

        // GET: /Jobs/Create (optionnel pour admin)
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Job job)
        {
            if (ModelState.IsValid)
            {
                job.DateCreation = DateTime.Now;
                _context.Jobs.Add(job);
                _context.SaveChanges();
                return RedirectToAction("Dashboard");
            }
            return View(job);
        }
    }
}
