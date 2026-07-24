using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCadastroDeContatos
{
    class Program
    {
        static void MenuPrincipal()
        {
            Console.WriteLine("========== Menu Principal ============");
            Console.WriteLine("| 1 - Adicionar um contato           |");
            Console.WriteLine("| 2 - Listar os contatos             |");
            Console.WriteLine("| 3 - Procurar Contatos              |");
            Console.WriteLine("| 4 - Remover contato                |");
            Console.WriteLine("| 5 - Sair                           |");
            Console.WriteLine("|====================================|");
            Console.WriteLine("| Escolha uma opção:                 |");
        }

        static void Main(string[] args)
        {

            List<string> NomeContatos = new List<string>();
            List<string> TelefoneContatos = new List<string>();

            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                MenuPrincipal();
                int.TryParse(Console.ReadLine(), out int opcao);
                Console.Clear();

                switch (opcao)
                {
                    case 1:

                        Console.WriteLine("Digite o nome do contato: ");
                        string NomeCtt = Console.ReadLine();
                        NomeContatos.Add(NomeCtt);
                        Console.Clear();

                        Console.WriteLine("Digite o telefone do contato: ");
                        string NumeroContato = Console.ReadLine();
                        TelefoneContatos.Add(NumeroContato);
                        Console.Clear();

                        Console.WriteLine("Cadastro concluido com sucesso");
                        Console.WriteLine("Aperte qualquer tecla...");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 2:

                        foreach(string nomes in NomeContatos)
                        {
                            Console.WriteLine($"{nomes}");                          
                        }

                        foreach(string telefones in TelefoneContatos)
                        {
                            Console.WriteLine($"{telefones}");
                        }
                   
                        Console.ReadKey();
                        break;

                    case 3:

                        Console.WriteLine("Digite o nome do Contato: ");
                        string ProcurarContato = Console.ReadLine();
                        NomeContatos.Contains(ProcurarContato);

                        if (NomeContatos.Contains(ProcurarContato))
                        {
                            Console.WriteLine($"{ProcurarContato}");
                        }
                        else
                        {
                            Console.WriteLine("Esse contato não existe!");
                        }
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
