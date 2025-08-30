using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NemeShop.Models;


namespace NemeShop.Controllers
{
    public class AccountController : Controller
    {
        private readonly QuanLyTapHoaContext _context;
        public AccountController(QuanLyTapHoaContext context) => _context = context;

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string matKhau)
        {
            var user = await _context.QuanTriViens.FirstOrDefaultAsync(x => x.Email == email && x.MatKhau == matKhau);
            if (user != null)
            {
                HttpContext.Session.SetString("AdminEmail", user.Email);
                HttpContext.Session.SetString("AdminId", user.MaQtv.ToString());
                return RedirectToAction("Index", "Home");
            }

            // Try customer login
            var kh = await _context.KhachHangs.FirstOrDefaultAsync(x => x.Email == email && x.MatKhau == matKhau);
            if (kh != null)
            {
                HttpContext.Session.SetString("MaKh", kh.MaKh.ToString());
                HttpContext.Session.SetString("UserEmail", kh.Email ?? "");
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Sai email hoặc mật khẩu";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
