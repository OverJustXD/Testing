using Microsoft.AspNetCore.Mvc;
using Domain.Models;
using System.Security.Cryptography;
using System.Text;
using DAL.Context;

namespace WebApp.Controllers
{
    public class UserController : Controller
    {
        private readonly LibraryContext _context;

        public UserController(LibraryContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View(new RegisterViewModel()); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (_context.Users.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email already exists");
                return View(model);
            }

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                PasswordHashed = HashPassword(model.Password),
                Books = new List<Book>()
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }




        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            string hashed = HashPassword(password);
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.PasswordHashed == hashed);
            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.id);
                HttpContext.Session.SetString("UserName", user.Name);
                return RedirectToAction("Index", "Book");
            }

            ModelState.AddModelError("", "Invalid email or password");
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public IActionResult Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login");

            var user = _context.Users.FirstOrDefault(u => u.id == userId.Value);
            if (user == null)
                return RedirectToAction("Login");

            return View(user);
        }

        public IActionResult EditProfile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login");

            var user = _context.Users.FirstOrDefault(u => u.id == userId.Value);
            if (user == null)
                return RedirectToAction("Login");

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(User user, string? newPassword)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login");

            var existingUser = _context.Users.FirstOrDefault(u => u.id == userId.Value);
            if (existingUser == null)
                return RedirectToAction("Login");

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;

            if (!string.IsNullOrEmpty(newPassword))
            {
                existingUser.PasswordHashed = HashPassword(newPassword);
            }

            _context.SaveChanges();

            HttpContext.Session.SetString("UserName", existingUser.Name);

            return RedirectToAction("Profile");
        }
    }
}
