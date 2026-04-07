using poothales.Enuns;
using poothales.Models;
using poothales.Repositories;

namespace poothales.Services;

public class EmprestimoService
{
    public EmprestimoService(EmprestimoRepository emprestimoRepository)
    {
        _emprestimoRepository = emprestimoRepository;
    }
    private readonly EmprestimoRepository _emprestimoRepository;
    private const int prazoMaximo = 7;
    private const double valorMulta = 2.00;
    
    public void RealizarEmprestimo(Usuario usuario, Livro livro)
    {
        if(livro.StatusLivro == StatusLivroEnum.Emprestado)
        {
            System.Console.WriteLine($"Livro não disponível para empréstimo!");
            return;
        }

        if(usuario.LivrosEmprestados.Count >= 3)
        {
            System.Console.WriteLine("Usuário já possui 3 livros emprestados.");
            return;
        }

        var novoEmprestimo = new Emprestimo(usuario, livro);

        livro.AlterarStatus(StatusLivroEnum.Emprestado);

        usuario.LivrosEmprestados.Add(livro);

        _emprestimoRepository.Salvar(novoEmprestimo);
    }

    public string DevolverLivro(Usuario usuario, Livro livro, int diasQueFicou)
    {
        var emprestimo = _emprestimoRepository.ObterAtivoPorLivro(livro.Id);
        string mensagemFinal = "Entrega realizada dentro do prazo.";

        if(emprestimo == null)
            return "Registro de empréstimo não encontrado.";
        

        if(diasQueFicou > prazoMaximo)
        {
            int diasAtraso = diasQueFicou - prazoMaximo;
            double calculoMulta = diasAtraso * valorMulta;
            mensagemFinal = $"Atraso de {diasAtraso} dias. Multa: R${calculoMulta:F2}";
        }

        emprestimo.Ativo = false;

        livro.AlterarStatus(StatusLivroEnum.Disponivel);

        usuario.LivrosEmprestados.Remove(livro);

        return mensagemFinal;
    }

}
