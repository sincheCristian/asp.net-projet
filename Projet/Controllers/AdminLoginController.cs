using Microsoft.AspNetCore.Mvc;

namespace Projet.Controllers
{
    public class AdminLoginController : Controller
    {
        private const string AdminPassword = "12345";

        // GET: AdminLogin
        public IActionResult Index()
        {
            return View();
        }

        // POST: AdminLogin
        [HttpPost]
        public IActionResult Index(string password)
        {
            if (password == AdminPassword)
            {
                // Stocker un petit indicateur de session
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Index", "Admin");
            }
            ViewBag.Message = "Hatalı şifre! Lütfen doğru şifre girmenize gerekiyor";
            return View();
        }
    }
}
