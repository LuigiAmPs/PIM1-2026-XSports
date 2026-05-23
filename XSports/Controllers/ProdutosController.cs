using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using XSports.Data;
using XSports.Models;

namespace XSports.Controllers
{
    [Authorize]
    public class ProdutosController : Controller
    {
        private readonly AppDbContext _context;

        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }

        // LISTAR PRODUTOS - BARRA DE PESQUISA
        public IActionResult Index(string pesquisa)
        {
            // Busca todos os produtos
            var produtos = _context.Produtos.AsQueryable();

            // Verifica se foi digitado algo
            if (!string.IsNullOrEmpty(pesquisa))
            {
                produtos = produtos.Where(p =>
                    p.Nome.Contains(pesquisa) ||
                    p.Marca.Contains(pesquisa) ||
                    p.Categoria.Contains(pesquisa)
                );
            }

            // Envia resultado para View
            return View(produtos.ToList());
        }

        // ABRIR FORMULÁRIO DE CRIAÇÃO
        public IActionResult Create()
        {
            return View();
        }

        // SALVAR PRODUTO NO BANCO
        [HttpPost]
        public async Task<IActionResult> Create(Produto produto, IFormFile ImagemArquivo)
        {
            try
            {
                if (ImagemArquivo == null || ImagemArquivo.Length == 0)
                {
                    ModelState.AddModelError(nameof(ImagemArquivo), "Selecione uma imagem para o produto.");
                    return View(produto);
                }

                // Verifica se uma imagem foi enviada
                if (ImagemArquivo != null && ImagemArquivo.Length > 0)
                {
                    // Pega o nome da imagem
                    var nomeArquivo = Path.GetFileName(ImagemArquivo.FileName);

                    // Caminho onde a imagem será salva
                    var caminho = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/imagens",
                        nomeArquivo
                    );

                    // Salva a imagem na pasta
                    using (var stream = new FileStream(caminho, FileMode.Create))
                    {
                        await ImagemArquivo.CopyToAsync(stream);
                    }

                    // Salva o caminho da imagem no banco
                    produto.Imagem = "/imagens/" + nomeArquivo;
                }

                // Salva o produto no banco
                _context.Produtos.Add(produto);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return Content(ex.InnerException?.Message ?? ex.Message);
            }
        }

        // EDITAR - GET
        public IActionResult Edit(int id)
        {
            var produto = _context.Produtos.Find(id);

            if (produto == null)
            {
                return NotFound();
            }

            return View(produto);
        }

        // EDITAR - POST
        [HttpPost]
        public IActionResult Edit(Produto produto)
        {
            if (ModelState.IsValid)
            {
                _context.Produtos.Update(produto);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(produto);
        }

        // EXCLUIR
        [HttpPost]
        public IActionResult DeleteConfirmed(int IdProduto)
        {
            var produto =
                _context.Produtos.Find(IdProduto);

            if (produto == null)
            {
                return NotFound();
            }

            _context.Produtos.Remove(produto);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}
