using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaWeb.Data;
using BibliotecaWeb.Models;

namespace BibliotecaWeb.Controllers
{
    public class LivroController : Controller
    {
        private readonly BibliotecaContext _context;

        public LivroController(BibliotecaContext context)
        {
            _context = context;
        }

        // Lista todos os livros
        public IActionResult Index()
        {
            var livros = _context.Livros.ToList();
            return View(livros);
        }

        public IActionResult Details(int id)
        {
            var livro = _context.Livros
                .Include(l => l.Autor)
                .FirstOrDefault(l => l.Id == id);

            if (livro == null) return NotFound();

            if (id == 1) { // Dom Casmurro
                ViewBag.Genero = "Realismo / Romance";
                ViewBag.Editora = "Livraria Garnier";
                ViewBag.ResumoDetalhado = "Uma das obras mais importantes da literatura brasileira, narra as memórias de Bento Santiago e a dúvida eterna sobre a fidelidade de Capitu.";
            } 
            else if (id == 2) { // Harry Potter
                ViewBag.Genero = "Fantasia / Aventura";
                ViewBag.Editora = "Bloomsbury Publishing";
                ViewBag.ResumoDetalhado = "O início da jornada de um jovem órfão que descobre ser um bruxo e precisa enfrentar o maior bruxo das trevas de todos os tempos.";
            }
            else if (id == 3) { // Duna
                ViewBag.Genero = "Ficção Científica";
                ViewBag.Editora = "Chilton Books";
                ViewBag.ResumoDetalhado = "Em um futuro distante, famílias nobres lutam pelo controle do planeta deserto Arrakis e sua preciosa 'Especiaria'.";
            }
            else if (id == 4) { // 1984
                ViewBag.Genero = "Distopia / Ficção Política";
                ViewBag.Editora = "Secker & Warburg";
                ViewBag.ResumoDetalhado = "Um retrato aterrorizante de um regime totalitário onde o Grande Irmão vigia todos os seus passos.";
            }

            return View(livro);
        }
    }
}