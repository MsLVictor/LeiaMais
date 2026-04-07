using poothales.Models;
using poothales.Repositories;
using poothales.Services;
using poothales.UI;

var livroRepository = new LivroRepository();
var usuarioRepository = new UsuarioRepository();
var emprestimoRepository = new EmprestimoRepository();

var livroService = new LivroService(livroRepository);
var usuarioservice = new UsuarioService(usuarioRepository);
var emprestimoService = new EmprestimoService(emprestimoRepository);


var livro = new Livro("Teste", "Vitin MIZURA", 2025);
livroService.AdicionarLivro(livro);

Menu.MenuInicial(usuarioservice, livroService, emprestimoService);
