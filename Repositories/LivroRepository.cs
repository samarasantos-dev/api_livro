using Chapter.WebApi.Contexts;
using Chapter.WebApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace Chapter.WebApi.Repositories
{
    public class LivroRepository
    {
        private readonly ChapterContext _context;

        public LivroRepository(ChapterContext context)
        {
            _context = context;
        }

        public List<Livro> Listar()
        {
            return _context.Livros.ToList();
        }

        public Livro? BuscaPorId(int id)
        {
            return _context.Livros.Find(id);
        }

        public bool Atualizar(int id, Livro livro)
        {
            Livro? livroBuscado = _context.Livros.Find(id);

            if (livroBuscado == null)
            {
                return false;
            }

            livroBuscado.Titulo = livro.Titulo;
            livroBuscado.QuantidadePaginas = livro.QuantidadePaginas;
            livroBuscado.Disponivel = livro.Disponivel;

            _context.SaveChanges();
            return true;
        }

        public void Cadastrar(Livro livro)
        {
            _context.Livros.Add(livro);
            _context.SaveChanges();
        }
        //deleta o livro a partir de um id
        public void Deletar(int id)
        {
            //busca
            Livro livroBuscado = _context.Livros.Find(id);
            //remove o livro
            _context.Livros.Remove(livroBuscado);
            //salva
            _context.SaveChanges();
        }
    }
}