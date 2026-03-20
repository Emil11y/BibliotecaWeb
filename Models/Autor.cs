using System.Data;

namespace BibliotecaWeb.Models
{
    public class Autor
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public  DateTime?  DataNascimento { get; set; }

        public string Biografia { get; set; }

        public string Foto { get; set; }

        public virtual ICollection<Livro>? Livros { get; set; }
    }
}