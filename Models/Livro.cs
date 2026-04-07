using poothales.Enuns;

namespace poothales.Models;

public class Livro
{
    public Livro(string nome, string autor, int anoPublicacao)
    {
        Nome = nome;
        StatusLivro = StatusLivroEnum.Disponivel;
        Autor = autor;
        AnoPublicacao = anoPublicacao;
        _idAleatorio++;
        Id = _idAleatorio;
    }
    private static int _idAleatorio = 0;
    public int Id {get; private set;}
    public string Nome { get; private set; }
    public string Autor{get; private set;}
    public StatusLivroEnum StatusLivro { get; private set; }
    public int AnoPublicacao {get; private set;}

    public void AlterarStatus(StatusLivroEnum novoStatus) => StatusLivro = novoStatus; 
    public string ExibirLivro()
    {
        return $"Id: {Id} | Nome: {Nome} | Autor: {Autor} | Status: {StatusLivro}";
    }
}
