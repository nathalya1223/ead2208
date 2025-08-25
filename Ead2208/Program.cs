using System;
using Ead2208;

namespace Ead2208
{
    internal class Program
    {
        static void Main()
        {
            var filmeRepo = new FilmeRepositorio();
            var sessaoRepo = new SessaoRepositorio();

            while (true)
            {
                Console.WriteLine("\n===== MENU CINEMA =====");
                Console.WriteLine("1 - Cadastrar Filme");
                Console.WriteLine("2 - Listar Filmes");
                Console.WriteLine("3 - Cadastrar Sessão");
                Console.WriteLine("4 - Listar Sessões de um Filme");
                Console.WriteLine("5 - Atualizar Filme");
                Console.WriteLine("6 - Atualizar Sessão");
                Console.WriteLine("7 - Excluir Filme");
                Console.WriteLine("8 - Excluir Sessão");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha: ");

                var opcao = Console.ReadLine();

                if (opcao == "0")
                    break;

                try
                {
                    switch (opcao)
                    {
                        case "1":
                            Console.Write("Título: ");
                            var titulo = Console.ReadLine();
                            Console.Write("Gênero: ");
                            var genero = Console.ReadLine();
                            Console.Write("Ano: ");
                            var ano = int.Parse(Console.ReadLine());
                            filmeRepo.CadastrarFilme(new Filme { Titulo = titulo, Genero = genero, Ano = ano });
                            Console.WriteLine("Filme cadastrado com sucesso!");
                            break;

                        case "2":
                            var filmes = filmeRepo.ListarFilmes();
                            if (filmes.Count == 0)
                                Console.WriteLine("Nenhum filme cadastrado.");
                            else
                            {
                                foreach (var f in filmes)
                                    Console.WriteLine($"{f.IdFilme} - {f.Titulo} - {f.Genero} - {f.Ano}");
                            }
                            break;

                        case "3":
                            Console.Write("Id do Filme: ");
                            var idFilme = int.Parse(Console.ReadLine());
                            Console.Write("Data (yyyy-MM-dd): ");
                            var data = DateTime.Parse(Console.ReadLine());
                            Console.Write("Hora (HH:mm): ");
                            var hora = TimeSpan.Parse(Console.ReadLine());
                            sessaoRepo.CadastrarSessao(new Sessao { IdFilme = idFilme, Data = data, Hora = hora });
                            Console.WriteLine("Sessão cadastrada com sucesso!");
                            break;

                        case "4":
                            Console.Write("Id do Filme: ");
                            var idF = int.Parse(Console.ReadLine());
                            var sessoes = sessaoRepo.ListarSessoesPorFilme(idF);
                            if (sessoes.Count == 0)
                                Console.WriteLine("Nenhuma sessão cadastrada para este filme.");
                            else
                            {
                                foreach (var s in sessoes)
                                    Console.WriteLine($"{s.IdSessao} - {s.Data:dd/MM/yyyy} {s.Hora}");
                            }
                            break;

                        case "5":
                            Console.Write("Id do Filme: ");
                            var idFU = int.Parse(Console.ReadLine());
                            Console.Write("Novo Título: ");
                            var tU = Console.ReadLine();
                            Console.Write("Novo Gênero: ");
                            var gU = Console.ReadLine();
                            Console.Write("Novo Ano: ");
                            var aU = int.Parse(Console.ReadLine());
                            filmeRepo.AtualizarFilme(new Filme { IdFilme = idFU, Titulo = tU, Genero = gU, Ano = aU });
                            Console.WriteLine("Filme atualizado com sucesso!");
                            break;

                        case "6":
                            Console.Write("Id da Sessão: ");
                            var idSU = int.Parse(Console.ReadLine());
                            Console.Write("Nova Data (yyyy-MM-dd): ");
                            var dU = DateTime.Parse(Console.ReadLine());
                            Console.Write("Nova Hora (HH:mm): ");
                            var hU = TimeSpan.Parse(Console.ReadLine());
                            sessaoRepo.AtualizarSessao(new Sessao { IdSessao = idSU, Data = dU, Hora = hU });
                            Console.WriteLine("Sessão atualizada com sucesso!");
                            break;

                        case "7":
                            Console.Write("Id do Filme: ");
                            var idFD = int.Parse(Console.ReadLine());
                            filmeRepo.ExcluirFilme(idFD);
                            Console.WriteLine("Filme excluído com sucesso!");
                            break;

                        case "8":
                            Console.Write("Id da Sessão: ");
                            var idSD = int.Parse(Console.ReadLine());
                            sessaoRepo.ExcluirSessao(idSD);
                            Console.WriteLine("Sessão excluída com sucesso!");
                            break;

                        default:
                            Console.WriteLine("Opção inválida, tente novamente.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Entrada inválida! Por favor, insira dados no formato correto.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }
            }
        }
    }
}
