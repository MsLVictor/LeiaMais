using poothales.DTO;
using poothales.Models;
using poothales.Repositories;

namespace poothales.Services;

public class LivroService
{
    public LivroService(LivroRepository livroRepository)
    {
        _livroRepository = livroRepository;
    }

    private LivroRepository _livroRepository;

    public void CadastrarLivro(LivroDTO livro)
    {
        Livro livroObjeto = new Livro(livro.Nome, livro.Autor, livro.AnoPublicacao);
        _livroRepository.CadastrarLivro(livroObjeto);
    }

    public string ExibirLivro(Livro livro) => $"Id: {livro.Id} | Nome: {livro.Nome} | Autor: {livro.Autor} | Status: {livro.StatusLivro}";
}
