using poothales.Models;
using poothales.Repositories;
using poothales.Services;

namespace poothales.UI;

public static class Menu
{
    public static void MenuInicial(UsuarioService usuarioservice, LivroService livroService, EmprestimoService emprestimoService)
    {
        bool menuAtivo = true;

        while (menuAtivo)
        {
            int opcaoMenu;

            System.Console.WriteLine("==== Sistema Leia Mais ====\n");
            System.Console.WriteLine("1 - Cadastrar Livro");
            System.Console.WriteLine("2 - Listar Livros");
            System.Console.WriteLine("3 - Excluir Livro\n");

            System.Console.WriteLine("4 - Cadastrar Usuário");
            System.Console.WriteLine("5 - Listar Usuários");
            System.Console.WriteLine("6 - Excluir Usuário\n");
            
            System.Console.WriteLine("7 - Fazer Empréstimo");
            System.Console.WriteLine("0 - sair");

            while (!int.TryParse(Console.ReadLine(), out opcaoMenu) || opcaoMenu < 0 || opcaoMenu > 7)
                System.Console.WriteLine("Opção inválida.");

            switch (opcaoMenu)
            {
                case 1:
                    CadastrarLivro(livroService);
                    break;
                case 2:
                    ListarLivros(livroService);
                    break;
                case 3:
                    DeletarLivro(livroService);
                    break;
                case 4:
                    
                    break;
                case 5:

                    break;
                case 6:

                break;

                case 7:

                break;

                case 0:
                    menuAtivo = false;
                    break;
            }
        }
    }

    private static void CadastrarLivro(LivroService livroService)
    {
        System.Console.WriteLine("Digite o nome do Livro:");

        string nomeLivro = Console.ReadLine();

        while(string.IsNullOrWhiteSpace(nomeLivro))
        {
            System.Console.WriteLine("Nome do livro não pode ser Vazio.");
            nomeLivro = Console.ReadLine();
        }

        System.Console.WriteLine("Escreva o nome do autor:");

        string nomeAutor = Console.ReadLine();

        while(string.IsNullOrWhiteSpace(nomeAutor))
        {
            System.Console.WriteLine("Nome do Autor não pode ser Vazio.");
            nomeAutor = Console.ReadLine();
        }

        System.Console.WriteLine("Digite o ano de lançamento do livro: ");

        int anoPublicacao;

        while(!int.TryParse(Console.ReadLine(), out anoPublicacao) || anoPublicacao > DateTime.Now.Year || anoPublicacao < 1000)
            System.Console.WriteLine("Ano de publicação inválido.");

        var livro = new Livro(nomeLivro, nomeAutor, anoPublicacao);

        livroService.AdicionarLivro(livro);
    }
    private static void ListarLivros(LivroService livroService)
    {
        var livros = livroService.ListarLivros();

                    foreach (var livro in livros)
                        System.Console.WriteLine(livro.ExibirLivro());

                    Console.WriteLine("Digite alguma tecla para continuar.");
                    Console.ReadKey();
    }

    private static void DeletarLivro(LivroService livroService)
    {
        System.Console.WriteLine("=== EXCLUIR LIVRO ===");
        var listaParaDeletar = livroService.ListarLivros();

        foreach(var livro in listaParaDeletar)
            System.Console.WriteLine(livro.ExibirLivro());

        System.Console.WriteLine("\nDigite o Id do livro que deseja Excluir.");
        
        int idLivro;

        while(!int.TryParse(Console.ReadLine(), out idLivro) || idLivro < 1 )
            System.Console.WriteLine("Id tem que ser um número acima de zero.");
        
        livroService.DeletarLivro(idLivro);

        Console.ReadKey();
    }
}
