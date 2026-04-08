
using poothales.Models;

namespace poothales.Repositories;

public class LivroRepository
{
    private readonly List<Livro> ListaDeLivros = new List<Livro>();

    public string CadastrarLivro(Livro livro)
    {
        ListaDeLivros.Add(livro);
        return "Livro adicionado com sucesso!";
    }

    public Livro ExibirLivroPorId(int id)
    {
        var livro = ListaDeLivros.FirstOrDefault(l => l.Id == id);

        if(livro == null)
            return null;
        
            return livro;
    }
}
