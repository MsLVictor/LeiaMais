using poothales.Models;

namespace poothales.Repositories;

public class LivroRepository
{
    private readonly List<Livro> _lista = [];

    public void AdicionarLivro(Livro livro) => _lista.Add(livro);

    public List<Livro> ListarLivros() => _lista.ToList();

    public Livro BuscarPorId(int id) => _lista.FirstOrDefault(l => l.Id == id);
    
    public bool RemoverLivro(Livro livro) => _lista.Remove(livro);
}
