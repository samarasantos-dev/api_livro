using Chapter.WebApi.Models;
using Chapter.WebApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Chapter.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LivrosController : ControllerBase
    {
        private readonly LivroRepository _livroRepository;
        public LivrosController(LivroRepository livroRepository)
        {
            _livroRepository = livroRepository;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_livroRepository.Listar());
        }

        [HttpGet("{id}")] // busca pelo id passado
        public IActionResult BuscarPorId(int id)
        {
            Livro livro = _livroRepository.BuscaPorId(id);

            if (livro == null)
            {
                return NotFound();
            }

            return Ok(livro);
        }

        // PUT /api/livros/{id}
        // Recebe as informações do livro e atualiza o corpo da requisição
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Livro livro)
        {
            bool atualizado = _livroRepository.Atualizar(id, livro);

            if (!atualizado)
            {
                return NotFound();
            }

            return NoContent(); // equivale a StatusCode(204)
        }

        // post /api/livros/
        // recebe a info do livro que deseja salva do corpo da requisicao
        [HttpPost]
        public IActionResult Cadastrar(Livro livro)
        {
            _livroRepository.Cadastrar(livro);
            return StatusCode(201);
        }

        // delete /api/livros/{id}
        // o id passado no delete/api/livros/1
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            Livro livroBuscado = _livroRepository.BuscaPorId(id);

            if (livroBuscado == null)
            {
                return NotFound();
            }

            _livroRepository.Deletar(id);
            return StatusCode(204);
        }
    }
}