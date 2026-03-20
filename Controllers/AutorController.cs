using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaWeb.Data;
using BibliotecaWeb.Models;

namespace BibliotecaWeb.Controllers
{
    public class AutorController : Controller
    {
        private readonly BibliotecaContext _context;

        public AutorController(BibliotecaContext context)
        {
            _context = context;
        }

        // Lista todos os autores
        public IActionResult Index()
        {
            var autores = _context.Autores.ToList();
            return View(autores);
        }

        // Detalhes do autor com curiosidades da internet
        public IActionResult Details(int id)
        {
            var autor = _context.Autores.FirstOrDefault(a => a.Id == id);
            
            if (autor == null) return NotFound();

            // Informações extras buscadas da internet
            if (id == 1) { // Machado de Assis
                ViewBag.LocalNascimento = "Rio de Janeiro, Brasil";
                ViewBag.InfoExtra = "Joaquim Maria Machado de Assis foi um renomado escritor brasileiro. Autor de vasto legado que inclui romances, contos, poesias, peças de teatro, críticas, crônicas e correspondências. Nasceu no dia 21 de junho de 1839, no morro do Livramento no Rio de Janeiro. De origem humilde, durante a infância vendeu doces para ajudar a família.";
                ViewBag.Curiosidade = "Era conhecido como o 'Bruxo do Cosme Velho' e foi o primeiro presidente da Academia Brasileira de Letras.";
            }
            else if (id == 2) { // J.K. Rowling
                ViewBag.LocalNascimento = "Yate, Reino Unido";
                ViewBag.InfoExtra = "A escritora britânica Joanne Kathleen Rowling nasceu na cidade de Yate, nas proximidades de Bristol, na Inglaterra, em 31 de julho de 1965. Ela se tornaria célebre pela criação do bruxinho Harry Potter, que lhe renderia sete volumes de uma série premiada e aceita quase unanimemente pela crítica e pelo público.";
                ViewBag.Curiosidade = "Escreveu os primeiros esboços de Harry Potter em guardanapos de papel enquanto estava em um café.";
            }
            else if (id == 3) { // Frank Herbert
                ViewBag.LocalNascimento = "Tacoma, EUA";
                ViewBag.InfoExtra = "Frank Patrick Herbert Junior nasceu em 08 de outubro de 1920, em Tacoma,  Washington, em uma família pobre, que vivia dos recursos da produção rural. Seus avós paternos criaram em Tacoma uma espécie de comuna socialista e viviam em um grupo autônomo, no qual dividiam produção e recursos.";
                ViewBag.Curiosidade = "Trabalhou como fotógrafo na Marinha antes de se tornar um dos maiores nomes da ficção científica com 'Duna'.";
            }
            else if (id == 4) { // George Orwell
                ViewBag.LocalNascimento = "Motihari, Índia Britânica";
                ViewBag.InfoExtra = "George Orwell era o pseudônimo de Eric Arthur Blair, nascido a 25 de Junho de 1903 em Motihari, na Índia Britânica, onde seu pai trabalhava para o império inglês no Departamento de Ópio do Serviço Civil. Em 1911, mudou-se com sua mãe, francesa, e suas quatro irmãs para a Inglaterra. Estudou, inicialmente, na Escola São Cipriano, e posteriormente no Wellington College e no Eton College, os dois mais prestigiados internatos ingleses."; 
                ViewBag.Curiosidade = "Lutou na Guerra Civil Espanhola e usou essa experiência traumática para escrever suas críticas políticas.";
            }

            return View(autor);
        }
    }
}