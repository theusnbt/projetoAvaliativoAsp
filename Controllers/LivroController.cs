using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using projetoAvaliativoCidade.Models;
using projetoAvaliativoCidade.Repositories;

namespace projetoAvaliativoCidade.Controllers
{
    [Authorize]
    public class LivroController : Controller
    {
        private readonly ILivroRepositorio _livroRepositorio;

        public LivroController(ILivroRepositorio livroRepositorio)
        {
            _livroRepositorio = livroRepositorio;
        }

        public IActionResult Index()
        {
            var livros = _livroRepositorio.Listar();
            return View(livros);
        }

        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cadastrar(LivroModel livro)
        {
            if (!string.IsNullOrWhiteSpace(livro.Isbn) && _livroRepositorio.IsbnExiste(livro.Isbn))
            {
                ModelState.AddModelError(nameof(livro.Isbn), "Já existe um livro com esse ISBN");
            }

            if (!ModelState.IsValid)
            {
                return View(livro);
            }

            _livroRepositorio.Inserir(livro);
            TempData["Sucesso"] = "Livro cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
    }
}