namespace poothales.Models;

public class Usuario
{

    public Usuario(string nome, string email, string telefone)
    {
        _idUsuarioAleatorio++;
        Id = _idUsuarioAleatorio;
        Nome = nome;
        Email = email;
        Telefone = telefone;
    }
    private static int _idUsuarioAleatorio = 0;
    public int Id {get;private set;}
    public string Nome {get; private set;}
    public string Email {get; private set;}
    public string Telefone {get; private set;}
    public List<Livro> LivrosEmprestados {get; set;} = [];

    
}
