using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using XSports.Data;
using XSports.Models;

namespace XSports.Controllers
{
    public class MovimentacoesController : Controller
    {
        private readonly AppDbContext _context;

        public MovimentacoesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Movimentacoes
        public async Task<IActionResult> Index()
        {
            var lista = await _context.Movimentacoes
                .OrderByDescending(m => m.DataMovimentacao)
                .Take(10)
                .ToListAsync();

            return View(lista);
        }

        // GET: /Movimentacoes/Create
        public async Task<IActionResult> Create()
        {
            await PopulateProdutosAsync();
            return View();
        }

        // POST: /Movimentacoes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movimentacao movimentacao)
        {
            if (!ModelState.IsValid)
            {
                await PopulateProdutosAsync();
                return View(movimentacao);
            }

            var produto = await _context.Produtos.FindAsync(movimentacao.IdProduto);
            if (produto == null)
            {
                ModelState.AddModelError(nameof(movimentacao.IdProduto), "Selecione um produto válido.");
                await PopulateProdutosAsync();
                return View(movimentacao);
            }

            if (movimentacao.Quantidade <= 0)
            {
                ModelState.AddModelError(nameof(movimentacao.Quantidade), "A quantidade deve ser maior que zero.");
                await PopulateProdutosAsync();
                return View(movimentacao);
            }

            switch (movimentacao.Tipo)
            {
                case "Venda":
                case "Troca":
                    if (produto.Quantidade < movimentacao.Quantidade)
                    {
                        ModelState.AddModelError(nameof(movimentacao.Quantidade), "Quantidade insuficiente em estoque para esta movimentação.");
                        await PopulateProdutosAsync();
                        return View(movimentacao);
                    }

                    produto.Quantidade -= movimentacao.Quantidade;
                    break;

                default:
                    ModelState.AddModelError(nameof(movimentacao.Tipo), "Selecione um tipo válido de movimentação.");
                    await PopulateProdutosAsync();
                    return View(movimentacao);
            }

            movimentacao.DataMovimentacao = DateTime.Now;

            _context.Movimentacoes.Add(movimentacao);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateProdutosAsync()
        {
            ViewBag.Produtos = await _context.Produtos
                .OrderBy(p => p.Nome)
                .Select(p => new SelectListItem
                {
                    Value = p.IdProduto.ToString(),
                    Text = p.Nome
                })
                .ToListAsync();
        }
    }
}
