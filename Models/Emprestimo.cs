
using poothales.Enuns;

namespace poothales.Models;

public class Emprestimo
{
    public Emprestimo(Usuario usuario, Livro livro)
    {
        Id = ++_idContadorEmprestimos;
        Usuario = usuario;
        Livro = livro;
        DataSaida = DateTime.Now;
        Ativo = true;
    }

    private readonly static List<Emprestimo> HistoricoEmprestimos = [];
    private static int _idContadorEmprestimos = 0;
    public int Id { get; private set; }
    public Usuario Usuario { get; private set; }
    public Livro Livro { get; private set; }
    public DateTime DataSaida { get; private set; }
    public bool Ativo { get; set; }

}
