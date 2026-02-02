using Contatos;
using static ContatoNaoExiste;

class Program
{
    static void Main()
    {
        Agenda minhaAgenda = new Agenda(3);
        bool rodando = true;

        while (rodando)
        {
            try
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1 - Consultar Contato");
                Console.WriteLine("2 - Adicionar Contato");
                Console.WriteLine("3 - Sair");
                Console.Write("Escolha uma opção: ");

                int opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Console.Write("Digite o nome para busca: ");
                        string nomeBusca = Console.ReadLine();
                        var encontrado = minhaAgenda.ConsultarContato(nomeBusca);
                        Console.WriteLine($"Encontrado: {encontrado}");
                        break;
                    case 2:
                        Console.Write("Digite o nome do contato: ");
                        string nome = Console.ReadLine();
                        Console.Write("Digite o telefone do contato: ");
                        string telefone = Console.ReadLine();
                        var novoContato = new Contato(nome, telefone);
                        minhaAgenda.AdicionarContato(novoContato);
                        Console.WriteLine("Contato adicionado com sucesso!");
                        break;
                    case 3:
                        rodando = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break; 
                }
            }
            catch (ContatoNaoExiste ex) { Console.WriteLine(ex.Message); }
            catch (AgendaCheiaException ex) { Console.WriteLine(ex.Message); }
            // Captura erro de tipo de dado (ex: digitar 'abc' no menu)
            catch (FormatException) { Console.WriteLine("Erro: Você deve digitar um número válido."); }
            // Captura qualquer outro erro inesperado
            catch (Exception ex) { Console.WriteLine($"Erro inesperado: {ex.Message}"); }
        }

    }
}