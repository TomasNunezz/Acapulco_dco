using System.Security.Claims;
using Acapulco.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Acapulco.Controllers
{
    [Authorize]
    public class ComprasController : Controller
    {
        private readonly AcapulcoDbContext _context;

        public ComprasController(AcapulcoDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var compras = await _context.Compras
                .Include(c => c.Items)
                .ThenInclude(i => i.Producto)
                .Where(c => c.UsuarioId == usuarioId)
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();

            return View(compras);
        }
    }
}