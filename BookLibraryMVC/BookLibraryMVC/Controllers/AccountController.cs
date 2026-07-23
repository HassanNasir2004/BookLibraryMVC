using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using BookLibraryMVC.Models;

namespace BookLibraryMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly BookLibraryContext db = new BookLibraryContext();

        // ── Helpers ─────────────────────────────────────────

        private string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }

        private void SetSession(User user)
        {
            Session["UserID"] = user.UserID;
            Session["Name"]   = user.Name;
            Session["Email"]  = user.Email;
            Session["Role"]   = user.Role;
        }

        // ── Login ────────────────────────────────────────────

        [HttpGet]
        public ActionResult Login()
        {
            if (Session["UserID"] != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var hashed = HashPassword(model.Password);
            var user   = db.Users.FirstOrDefault(u =>
                             u.Email == model.Email && u.Password == hashed);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            SetSession(user);

            return user.Role == "Admin"
                ? RedirectToAction("Dashboard", "Admin")
                : RedirectToAction("Index",     "Borrowing");
        }

        // ── Register ─────────────────────────────────────────

        [HttpGet]
        public ActionResult Register()
        {
            if (Session["UserID"] != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (db.Users.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email already registered.");
                return View(model);
            }

            var user = new User
            {
                Name     = model.Name,
                Email    = model.Email,
                Password = HashPassword(model.Password),
                Role     = "Student"
            };

            db.Users.Add(user);
            db.SaveChanges();
            SetSession(user);

            return RedirectToAction("Index", "Borrowing");
        }

        // ── Logout ───────────────────────────────────────────

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
