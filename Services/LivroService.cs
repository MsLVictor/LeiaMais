using poothales.Enuns;
using poothales.Models;
using poothales.Repositories;

namespace poothales.Services;

public class LivroService
{
    public LivroService(LivroRepository repository)
    {
        _repository = repository;
    }
    private readonly LivroRepository _repository;

    public void AdicionarLivro(Livro livro) => _repository.AdicionarLivro(livro);
    
    public void DeletarLivro(int id)
    {
        var livro = _repository.BuscarPorId(id);

        if(livro == null)
        {
            Console.WriteLine("Id inexistente.");
            return;
        }

        if(livro.StatusLivro == StatusLivroEnum.Emprestado)
        {
            Console.WriteLine("ERRO: Livro está Emprestado e não pode ser Excluído do sistema.");
        }

        _repository.RemoverLivro(livro);
        Console.WriteLine($"Livro excluído com sucesso!");
    }

    public List<Livro> ListarLivros() => _repository.ListarLivros();
}
