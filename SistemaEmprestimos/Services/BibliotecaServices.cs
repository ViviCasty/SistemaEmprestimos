using SistemaEmprestimos.Models;
using System;


namespace SistemaEmprestimos.Services
{
    class BibliotecaServices
    {
        private List<Livro> livros = new List<Livro>();
        // quantos livros quisermos diferente de Livro[] livros = new Livro[100];
        private List<Usuario> usuarios = new List<Usuario>();
        private List<Emprestimo> emprestimos = new List<Emprestimo>();

        private int livroIdCounter = 1;
        private int usuarioIdCounter = 1;
        private int emprestimoIdCounter = 1;
        // porque n temos banco de dados


        public void MenuPrincipal()
        {
            while (true)
            {
                Console.WriteLine("\n =========== Menu Biblioteca ==============");
                Console.WriteLine("1. Gerenciar Livros");
                Console.WriteLine("2. Gerenciar Usuários");
                Console.WriteLine("3. Gerenciar Emprestimos");
                Console.WriteLine("0. Sair");

                Console.Write("Escolha: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": MenuLivros(); break;
                    case "2": MenuUsuarios(); break;
                    case "3": MenuEmprestimos(); break;
                    case "0": return;
                    default: Console.WriteLine("Opcao inválida"); break;

                }
            }
        }

        private void MenuLivros() //so pode chamar na classe e n no program
        {
            while (true)
            {
                Console.WriteLine("\n =========== Gerenciamento de Livros ==============");
                Console.WriteLine("1. Adicionar Livros");
                Console.WriteLine("2. Listar Livros");
                Console.WriteLine("3. Atualizar Livro");
                Console.WriteLine("4. Remover Livro");
                Console.WriteLine("0. Voltar");

                Console.Write("Escolha: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": AdicionarLivro(); break;
                    case "2": ListarLivros(); break;
                    case "3": AtualizarLivro(); break;
                    case "4": RemoverLivro(); break;
                    case "0": return;
                    default: Console.WriteLine("Opcao inválida"); break;

                }
            }

        }

        private void MenuUsuarios() //so pode chamar na classe e n no program
        {
            while (true)
            {
                Console.WriteLine("\n =========== Gerenciamento de Usuarios ==============");
                Console.WriteLine("1. Adicionar Usuario");
                Console.WriteLine("2. Listar Usuarios");
                Console.WriteLine("3. Atualizar Usuario");
                Console.WriteLine("4. Remover Usuario");
                Console.WriteLine("0. Voltar");

                Console.Write("Escolha: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": AdicionarUsuario(); break;
                    case "2": ListarUsuario(); break;
                    case "3": AtualizarUsuario(); break;
                    case "4": RemoverUsuario(); break;
                    case "0": return;
                    default: Console.WriteLine("Opcao inválida"); break;

                }
            }

        }

        private void MenuEmprestimos() //so pode chamar na classe e n no program
        {
            while (true)
            {
                Console.WriteLine("\n =========== Gerenciamento de Emprestimo ==============");
                Console.WriteLine("1. Adicionar Emprestimo");
                Console.WriteLine("2. Listar Emprestimos");
                Console.WriteLine("3. Devolver Livro");
                Console.WriteLine("4. Historico de emprestimos por usuário");
                Console.WriteLine("0. Voltar");

                Console.Write("Escolha: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": AdicionarEmprestimo(); break;
                    case "2": ListarEmprestimosAtivos(); break;
                    case "3": DevolverLivro(); break;
                    case "4": HistoricoEmprestimoUsuario(); break;
                    case "0": return;
                    default: Console.WriteLine("Opcao inválida"); break;

                }
            }

        }

        // MÉTODOS DE LIVROS

        private void AdicionarLivro()
        {
            Console.Write("Título: ");
            string titulo = Console.ReadLine();

            Console.Write("Autor: ");
            string autor = Console.ReadLine();

            livros.Add(new Livro { Id = livroIdCounter++, Titulo = titulo, Autor = autor });

            Console.WriteLine("Livro Adicionado com Sucesso");



        }

        private void ListarLivros()
        {
            Console.WriteLine("\n Lista de livros");

            foreach (var livro in livros)
            {
                string status = livro.Disponivel ? "Disponível" : "Emprestado";
                Console.WriteLine($"ID: {livro.Id} | Título: {livro.Titulo} | Autor: {livro.Autor} | {status}");
            }
        }

        private void AtualizarLivro()
        {
            // buscar o livro

            Console.Write("ID do livro a ser atualizado: ");
            int id = Convert.ToInt32(Console.ReadLine());


            Livro livro = livros.FirstOrDefault(l => l.Id == id);


            if (livro != null)
            {
                Console.Write("Novo Titulo: ");
                livro.Titulo = Console.ReadLine();

                Console.Write("Novo Autor: ");
                livro.Autor = Console.ReadLine();

                Console.WriteLine("Livro Atualizado!");
            }
            else
            {
                Console.WriteLine("Livro não localizado!");
            }


        }

        private void RemoverLivro()
        {
            Console.Write("ID do livro a ser removido: ");
            int id = Convert.ToInt32(Console.ReadLine());

            livros.RemoveAll(l => l.Id == id);

            Console.WriteLine("Livro Removido");





        }

        // MÉTODOS DE USUARIOS

        private void AdicionarUsuario()
        {
            Console.Write("Digite seu Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Digite seu Email: ");
            string email = Console.ReadLine();

            Usuario usuario = new Usuario()
            {
                Id = usuarioIdCounter++,
                Nome = nome,
                Email = email,
            };

            usuarios.Add(usuario);

            Console.WriteLine("Usuário adicionado!");
        }


        private void ListarUsuario()
        {
            Console.WriteLine("\n Lista de Usuários");
            foreach (var usuario in usuarios)
            {
                Console.WriteLine($"ID: {usuario.Id} | Nome: {usuario.Nome} | Email: {usuario.Email}");
            }
        }

        private void AtualizarUsuario()
        {

            Console.Write("ID do usuario a ser atualizado: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Usuario usuario = usuarios.FirstOrDefault(user => user.Id == id);

            if (usuario != null) // se o id n conseguir ser convertido
            {
                Console.Write("Novo Nome: ");
                usuario.Nome = Console.ReadLine();

                Console.Write("Novo Email: ");
                usuario.Email = Console.ReadLine();

                Console.WriteLine("Usuário atualizado!");
            }
            else
            {

                Console.WriteLine("Usuário não localizado!");
            }



        }

        private void RemoverUsuario()
        {
            Console.Write("ID do usuario a ser removido: ");
            int id = Convert.ToInt32(Console.ReadLine());
            usuarios.RemoveAll(user => user.Id == id);
            Console.WriteLine("Usuário removido!");
        }

        // MÉTODOS DE EMPRÉSTIMOS

        private void AdicionarEmprestimo()
        {
            Console.Write("Id do livro: ");
            int livroId = Convert.ToInt32(Console.ReadLine());

            Livro livro = livros.FirstOrDefault(livro => livro.Id == livroId && livro.Disponivel);

            if (livro == null)
            {
                Console.WriteLine("Livro não disponível ou não encontrado.");
                return;
            }
            Console.Write("Id do usuario: ");
            int usuarioid = Convert.ToInt32(Console.ReadLine());

            if (!usuarios.Any(usuario => usuario.Id == usuarioid)) // retorna true ou false
            {
                Console.WriteLine("Livro não disponível ou não encontrado.");
                return;
            }

            emprestimos.Add(new Emprestimo
            {
                Id = emprestimoIdCounter++,
                LivroId = livroId,
                UsuarioId = usuarioid
            });

            livro.Disponivel = false;

            Console.WriteLine("Emprestimo registrado");


        }

        private void ListarEmprestimosAtivos()
        {
            List<Emprestimo> ativos = emprestimos.Where(emprestimo => emprestimo.DataDevolucao == null).ToList();

            Console.WriteLine("\n Lista de Emprestimos");

            foreach (Emprestimo emprestimo in ativos)
            {
                Usuario usuario = usuarios.FirstOrDefault(user => user.Id == emprestimo.UsuarioId);
                Livro livro = livros.FirstOrDefault(livro => livro.Id == emprestimo.LivroId);

                Console.WriteLine($"ID: {emprestimo.Id} | Usuário: {usuario.Nome} | Livro: {livro.Titulo} | Data Emprestimo: {emprestimo.DataEmprestimo.ToShortDateString()} ");
            }
        }

        private void DevolverLivro()
        {
            Console.Write("ID do empréstimo: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Emprestimo emprestimo = emprestimos.FirstOrDefault(e => e.Id == id && e.DataDevolucao == null);
            if (emprestimo == null)
            {
                Console.WriteLine("Empréstimo não encontrado ou já devolvido.");

            }
            emprestimo.DataDevolucao = DateTime.Now;
            Livro livro = livros.FirstOrDefault(l => l.Id == emprestimo.LivroId);

            livro.Disponivel = true;

            Console.WriteLine("Livro devolvido com sucesso!");

        }

        private void HistoricoEmprestimoUsuario()
        {
            Console.Write("ID do Usuário: ");
            int usuarioId = Convert.ToInt32(Console.ReadLine());

            List<Emprestimo> historico = emprestimos.Where(e=> e.UsuarioId == usuarioId).ToList();

            foreach (Emprestimo emprestimo in historico)
            {
                Livro livro = livros.FirstOrDefault(l => l.Id == emprestimo.LivroId);
                string devolucao = emprestimo.DataDevolucao.HasValue ? emprestimo.DataDevolucao?.ToShortDateString() : "Em aberto";
                Console.WriteLine($" Livro: {livro.Titulo} | Empréstimo: {emprestimo.DataEmprestimo.ToShortDateString()} | Devolução: {devolucao}");
            }






        }
    }
}
