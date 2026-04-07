
namespace poothales.Models;

public class Emprestimo
{
    private static int _idContadorEmprestimos = 0;
    public int Id {get; private set;}
    public Usuario Usuario {get;private set;}
    public Livro Livro {get; private set;}
    public DateTime DataSaida {get; private set;}
    public bool Ativo {get; set;}

    public Emprestimo(Usuario usuario, Livro livro)
    {
        _idContadorEmprestimos++;
        Id = _idContadorEmprestimos;
        Usuario = usuario;
        Livro = livro;
        DataSaida = DateTime.Now;
        Ativo = true;
    }
}
