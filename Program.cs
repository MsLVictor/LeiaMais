using poothales.DTO;
using poothales.Enuns;
using poothales.Models;
using poothales.Repositories;
using poothales.Services;
using poothales.UI;

LivroRepository livroRepository = new LivroRepository();
LivroService livroService = new LivroService(livroRepository);

int opcaoEscolha;

while (true)
{
    opcaoEscolha = Menu.MenuInicial();

    switch (opcaoEscolha)
    {
        case 1:

            break;
        case 2:
            LivroDTO livro = Menu.CadastrarLivro();
            livroService.CadastrarLivro(livro);
            break;
        case 3:

            break;
        case 4:

            break;
        case 5:

            break;
        case 6:

            break;

        case 7:

            break;
        case 8:

            break;
        case 9:

            break;
        case 0:
            break;
    }

}


// PreCadastros();
// MenuInicial();

// void MenuInicial()
// {
//     bool menuAtivo = true;

//     while (menuAtivo)
//     {
//         int opcaoMenu;

//         System.Console.WriteLine("==== Sistema Leia Mais ====\n");
//         System.Console.WriteLine("1 - Listar Livros");
//         System.Console.WriteLine("2 - Cadastrar Livro");
//         System.Console.WriteLine("3 - Excluir Livro\n");

//         System.Console.WriteLine("4 - Listar Usuários");
//         System.Console.WriteLine("5 - Cadastrar Usuário");
//         System.Console.WriteLine("6 - Excluir Usuário\n");

//         System.Console.WriteLine("7 - Listar todos os empréstimos");
//         System.Console.WriteLine("8 - Fazer Empréstimo");
//         System.Console.WriteLine("9 - Devolver emprestimo");

//         System.Console.WriteLine("0 - sair");

//         while (!int.TryParse(Console.ReadLine(), out opcaoMenu) || opcaoMenu < 0 || opcaoMenu > 7)
//             System.Console.WriteLine("Opção inválida.");

//         switch (opcaoMenu)
//         {
//             case 1:
//                 ListarLivros();
//                 break;
//             case 2:
//                 CadastrarLivro();
//                 break;
//             case 3:
//                 DeletarLivro();
//                 break;
//             case 4:

//                 break;
//             case 5:

//                 break;
//             case 6:

//                 break;

//             case 7:
//                  VizualizarTodosEmprestimos();
//                 break;
//             case 8:
//                 RealizarEmprestimo();
//                 break;
//             case 9:

//                 break;
//             case 0:
//                 menuAtivo = false;
//                 break;
//         }
//     }
// }


// void PreCadastros()
// {
//     Livro.AdicionarLivro(new Livro("Dom Casmurro", "Machado de Assis", 1899));
//     Livro.AdicionarLivro(new Livro("O Hobbit", "J.R.R. Tolkien", 1937));
//     Livro.AdicionarLivro(new Livro("1984", "George Orwell", 1949));
//     Livro.AdicionarLivro(new Livro("O Pequeno Príncipe", "Antoine de Saint-Exupéry", 1943));
//     Livro.AdicionarLivro(new Livro("C# Completo e POO", "Nélio Alves", 2020));

//     Usuario.AdicionaUsuario(new Usuario("Victor L.", "victor@email.com", "839165152"));
// }

// void ListarLivros()
// {
//     foreach (var livro in ListaLivros)
//         System.Console.WriteLine(livro.ExibirLivro());

//     Console.WriteLine("Digite alguma tecla para continuar.");
//     Console.ReadKey();
// }

// void CadastrarLivro()
// {
//     System.Console.WriteLine("Digite o nome do Livro:");

//     string nomeLivro = Console.ReadLine();

//     while (string.IsNullOrWhiteSpace(nomeLivro))
//     {
//         System.Console.WriteLine("Nome do livro não pode ser Vazio.");
//         nomeLivro = Console.ReadLine();
//     }

//     System.Console.WriteLine("Escreva o nome do autor:");

//     string nomeAutor = Console.ReadLine();

//     while (string.IsNullOrWhiteSpace(nomeAutor))
//     {
//         System.Console.WriteLine("Nome do Autor não pode ser Vazio.");
//         nomeAutor = Console.ReadLine();
//     }

//     System.Console.WriteLine("Digite o ano de lançamento do livro: ");

//     int anoPublicacao;

//     while (!int.TryParse(Console.ReadLine(), out anoPublicacao) || anoPublicacao > DateTime.Now.Year || anoPublicacao < 1000)
//         System.Console.WriteLine("Ano de publicação inválido.");

//     var livro = new Livro(nomeLivro, nomeAutor, anoPublicacao);

//     ListaLivros.Add(livro);
// }

// void DeletarLivro()
// {
//     System.Console.WriteLine("=== EXCLUIR LIVRO ===");
//     ListarLivros();

//     System.Console.WriteLine("\nDigite o Id do livro que deseja Excluir.");

//     int idLivro = 0;

//     while (!int.TryParse(Console.ReadLine(), out idLivro) || idLivro < 1)
//         System.Console.WriteLine("Id tem que ser um número acima de zero.");


//     var livro = ListaLivros.FirstOrDefault(l => l.Id == idLivro);

//     if (livro == null)
//     {
//         System.Console.WriteLine("Livro não existe.");
//         return;
//     }

//     ListaLivros.Remove(livro);
// }


// //usuario

// void VizualizarTodosEmprestimos()
// {
//     Console.WriteLine("=== LISTA DE EMPRESTIMOS ===");
//     foreach (var emprestimo in ListaEmprestimos)
//     {
//         Console.WriteLine($"Id Empréstimo: {emprestimo.Id} | Situação: {(emprestimo.Ativo ? "Ativo" : "Inativo")}");
//         Console.WriteLine($"Id Usuário: {emprestimo.Usuario.Id} Nome: {emprestimo.Usuario.Nome}");
//         Console.WriteLine($"Id Livro: {emprestimo.Livro.Id} | Título: {emprestimo.Livro.Nome} | Autor: {emprestimo.Livro.Autor} | Status: {emprestimo.Livro.StatusLivro}");
//     }
// }

// void RealizarEmprestimo()
// {
//     System.Console.WriteLine("Digite o Id do usuário pra fazer o empréstimo.");

//     int idUsuario;

//     while(!int.TryParse(Console.ReadLine(), out idUsuario))
//         System.Console.WriteLine("Id inválido ou inexistente");

//     var usuario = ListaUsuario.FirstOrDefault(u => u.Id == idUsuario);

//     if(usuario == null)
//     {
//         System.Console.WriteLine("Usuário não encontrado.");
//         return;
//     }



//     if (livro.StatusLivro == StatusLivroEnum.Emprestado)
//     {
//         Console.WriteLine($"Livro não disponível para empréstimo!");
//         return;
//     }

//     if (usuario.Historico.Count >= 3)
//     {
//         Console.WriteLine("Usuário já possui 3 Empréstimos ativos.");
//         return;
//     }

//     var novoEmprestimo = new Emprestimo(usuario, livro);

//     livro.AlterarStatus(StatusLivroEnum.Emprestado);

//     usuario.Historico.Add(novoEmprestimo);

//     ListaEmprestimos.Add(novoEmprestimo);
// }

// string DevolverLivro(int idEmprestimo, int diasQueFicou)
// {
//     var emprestimo = ListaEmprestimos.FirstOrDefault(e => e.Id == idEmprestimo && e.Ativo);
//     const int prazoMaximo = 7;
//     const double valorMultaDiaria = 2.0;

//     string mensagemFinal = "Devolução realizada com sucesso dentro do prazo.";

//     if (emprestimo == null)
//         mensagemFinal = "Empréstimo ativo ou não encontrado com esse Id.";

//     if (diasQueFicou > prazoMaximo)
//     {
//         int diasAtraso = diasQueFicou - prazoMaximo;
//         double valorTotalMulta = diasAtraso * valorMultaDiaria;
//         mensagemFinal = $"Devolução com atraso de {diasAtraso} dias. Multa: R$ {valorTotalMulta:F2}";
//     }

//     emprestimo.Livro.AlterarStatus(StatusLivroEnum.Disponivel);

//     emprestimo.Ativo = false;

//     emprestimo.Usuario.Historico.Remove(emprestimo);


//     return mensagemFinal;
// }
