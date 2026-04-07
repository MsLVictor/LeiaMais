using poothales.Models;
using poothales.Repositories;

namespace poothales.Services;

public class UsuarioService
{
    public UsuarioService(UsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository; 
    }
    private readonly UsuarioRepository _usuarioRepository;

    public void AdicionarUsuario(Usuario usuario) => _usuarioRepository.AdicionarUsuario(usuario);

    public void RemoverLivro(int Id)
    {
        var usuario = _usuarioRepository.BuscarUsuarioPorId(Id);

        if(usuario == null)
        {
            System.Console.WriteLine("Usuário  não encontrado");
            return;
        }

        if(usuario.LivrosEmprestados.Count > 0)
        {
            System.Console.WriteLine($"Não é possível remover {usuario.Nome}. ELe possui {usuario.LivrosEmprestados.Count} livros pendentes de devolução.");
            return;
        }

        _usuarioRepository.RemoverUsuario(usuario);
        System.Console.WriteLine($"{usuario.Nome} removido com sucesso!");   
    }

    public List<Usuario> Listar() => _usuarioRepository.ListarUsuarios();
}
