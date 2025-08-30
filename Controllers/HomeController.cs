using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NemeShop.Models;
using System.Linq;
using System.Threading.Tasks;

namespace NemeShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly QuanLyTapHoaContext _context;
        public HomeController(QuanLyTapHoaContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var products = await _context.SanPhams
                .Include(p => p.MaLoaiNavigation)
                .Where(p => p.TrangThai)
                .OrderByDescending(p => p.MaSp)
                .Take(24)
                .ToListAsync();

            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> SearchProducts(string q, int? cat, decimal? min, decimal? max, string sort = "popular", int page = 1, int pageSize = 24)
        {
            var query = _context.SanPhams.Include(p => p.MaLoaiNavigation).AsQueryable();
            query = query.Where(p => p.TrangThai);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(p => EF.Functions.Like(p.TenSp, $"%{q}%"));

            if (cat.HasValue) query = query.Where(p => p.MaLoai == cat.Value);
            if (min.HasValue) query = query.Where(p => p.DonGia >= min.Value);
            if (max.HasValue && max.Value > 0) query = query.Where(p => p.DonGia <= max.Value);

            query = sort switch
            {
                "priceAsc" => query.OrderBy(p => p.DonGia),
                "priceDesc" => query.OrderByDescending(p => p.DonGia),
                "newest" => query.OrderByDescending(p => p.MaSp),
                _ => query.OrderByDescending(p => p.PhanTramGiam)
            };

            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return PartialView("_ProductGridPartial", items);
        }
    }
}
