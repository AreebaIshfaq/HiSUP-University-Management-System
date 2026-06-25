using HiSUP.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HiSUP.Controllers
{
    public class HomeController : Controller
    {
        private readonly HiSUPContext _context;

        public HomeController(HiSUPContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, string role)
        {
            email = email?.Trim().ToLower();
            password = password?.Trim();
            role = role?.Trim();

            if (role == "Admin")
            {
                var admin = await _context.Admins
                    .FirstOrDefaultAsync(a =>
                        a.Email != null &&
                        a.Password != null &&
                        a.Email.ToLower() == email &&
                        a.Password == password &&
                        a.Status == "Active");

                if (admin != null)
                {
                    return RedirectToAction("Dashboard", "Admin");
                }

                TempData["Error"] = "Invalid admin email or password.";
                return RedirectToAction("Index", "Home");
            }

            if (role == "Student")
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(s =>
                        s.Email != null &&
                        s.Password != null &&
                        s.Email.ToLower() == email &&
                        s.Password == password &&
                        s.Status == "Active");

                if (student != null)
                {
                    return RedirectToAction("Dashboard", "Student", new { id = student.StudentID });
                }

                TempData["Error"] = "Invalid student email or password.";
                return RedirectToAction("Index", "Home");
            }

            if (role == "Faculty")
            {
                var faculty = await _context.Faculty
                    .FirstOrDefaultAsync(f =>
                        f.Email != null &&
                        f.Password != null &&
                        f.Email.ToLower() == email &&
                        f.Password == password &&
                        f.Status == "Active");

                if (faculty != null)
                {
                    return RedirectToAction("Dashboard", "Faculty", new { id = faculty.FacultyID });
                }

                TempData["Error"] = "Invalid faculty email or password.";
                return RedirectToAction("Index", "Home");
            }
            if (role == "Finance")
            {
                if (email == "finance@hisup.edu.pk" && password == "Finance@123")
                {
                    return RedirectToAction("Dashboard", "Finance");
                }

                TempData["Error"] = "Invalid finance email or password.";
                return RedirectToAction("Index", "Home");
            }

            TempData["Error"] = "Please select a valid portal.";
            return RedirectToAction("Index", "Home");
        }
    }
}