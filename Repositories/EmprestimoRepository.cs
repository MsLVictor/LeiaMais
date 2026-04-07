using poothales.Models;

namespace poothales.Repositories;

public class EmprestimoRepository
{
    private readonly List<Emprestimo> _historico = [];

    public void Salvar(Emprestimo emprestimo) => _historico.Add(emprestimo);

    public List<Emprestimo> ListarEmprestimos() => _historico;

    public Emprestimo ObterAtivoPorLivro(int livroId) => _historico.FirstOrDefault(e => e.Livro.Id == livroId && e.Ativo);
}
