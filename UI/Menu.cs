using poothales.DTO;

namespace poothales.UI;

public static class Menu
{
    public static int MenuInicial()
    {
        System.Console.WriteLine("==== Sistema Leia Mais ====\n");
        System.Console.WriteLine("1 - Listar Livros");
        System.Console.WriteLine("2 - Cadastrar Livro");
        System.Console.WriteLine("3 - Excluir Livro\n");

        System.Console.WriteLine("4 - Listar Usuários");
        System.Console.WriteLine("5 - Cadastrar Usuário");
        System.Console.WriteLine("6 - Excluir Usuário\n");

        System.Console.WriteLine("7 - Listar todos os empréstimos");
        System.Console.WriteLine("8 - Fazer Empréstimo");
        System.Console.WriteLine("9 - Devolver emprestimo");

        System.Console.WriteLine("0 - sair");

        int opcaoMenu;

        while (!int.TryParse(Console.ReadLine(), out opcaoMenu) || opcaoMenu < 0 || opcaoMenu > 7)
            System.Console.WriteLine("Opção inválida.");

        return opcaoMenu;

    }

    public static LivroDTO CadastrarLivro()
    {
        System.Console.WriteLine("Digite o nome do Livro:");

        string nomeLivro = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(nomeLivro))
        {
            System.Console.WriteLine("Nome do livro não pode ser Vazio.");
            nomeLivro = Console.ReadLine();
        }

        System.Console.WriteLine("Escreva o nome do autor:");

        string nomeAutor = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(nomeAutor))
        {
            System.Console.WriteLine("Nome do Autor não pode ser Vazio.");
            nomeAutor = Console.ReadLine();
        }

        System.Console.WriteLine("Digite o ano de lançamento do livro: ");

        int anoPublicacao;

        while (!int.TryParse(Console.ReadLine(), out anoPublicacao) || anoPublicacao > DateTime.Now.Year || anoPublicacao < 1000)
            System.Console.WriteLine("Ano de publicação inválido.");

        return new LivroDTO(nomeLivro, nomeAutor, anoPublicacao);
    }
}
