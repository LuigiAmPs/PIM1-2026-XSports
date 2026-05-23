using Microsoft.AspNetCore.Mvc;
using XSports.Data;

namespace XSports.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string pesquisa)
        {
            var produtos = _context.Produtos.AsQueryable();

            if (!string.IsNullOrEmpty(pesquisa))
            {
                produtos = produtos.Where(p =>
                    p.Nome.Contains(pesquisa));
            }

            return View(produtos.ToList());
        }
    }
}