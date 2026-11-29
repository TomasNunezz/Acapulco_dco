using Acapulco.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Acapulco.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminComprasController : Controller
    {
        private readonly AcapulcoDbContext _context;

        public AdminComprasController(AcapulcoDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var compras = await _context.Compras
                .Include(c => c.Items)
                .ThenInclude(i => i.Producto)
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();

            ViewBag.Emails = await _context.Users
                .ToDictionaryAsync(u => u.Id, u => u.Email);

            return View(compras);
        }
    }
}