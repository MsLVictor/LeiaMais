using poothales.Models;

namespace poothales.Repositories;

public class UsuarioRepository
{
    private readonly List<Usuario> _lista = [];

    public void AdicionarUsuario(Usuario usuario) => _lista.Add(usuario);

    public List<Usuario> ListarUsuarios() => _lista.ToList(); 

    public Usuario BuscarUsuarioPorId(int Id) => _lista.FirstOrDefault(l => l.Id == Id);

    public void RemoverUsuario(Usuario usuario) => _lista.Remove(usuario);    

}
