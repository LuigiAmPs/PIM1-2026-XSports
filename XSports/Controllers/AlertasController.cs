using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using XSports.Data;

namespace XSports.Controllers
{
    public class AlertasController : Controller
    {
        private readonly AppDbContext _context;

        public AlertasController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var produtosBaixoEstoque = await _context.Produtos
                .Where(p => p.Quantidade <= 3)
                .OrderBy(p => p.Quantidade)
                .ToListAsync();

            return View(produtosBaixoEstoque);
        }
    }
}
