using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaDeTarefas
{
    class Program
    {
        static void MenuPrincipal()
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(" ========== Menu Principal ========== ");
            Console.WriteLine("| 1 - Adicionar Tarefas              |");
            Console.WriteLine("| 2 - Monstrar Tarefas               |");
            Console.WriteLine("| 3 - Sair                           |");
            Console.WriteLine("|------------------------------------|");
            Console.WriteLine("| Escolha uma opção:                 |");
            Console.ResetColor();
        }

        static void MenuAdicionarTarefas()
        {
            Console.WriteLine(" ==========  Menu Tarefas  ========== ");
            Console.WriteLine("| 1 - Adicionar Tarefas              |");
            Console.WriteLine("| 2 - Monstrar Tarefas               |");
            Console.WriteLine("| 3 - Sair                           |");
            Console.WriteLine("|------------------------------------|");
            Console.WriteLine("| Escolha uma opção:                 |");
        }

        static void Main(string[] args)
        {
            string[] Tarefas = new string[100];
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
                        for (int repetir = 0; repetir < Tarefas.Length; repetir++)
                        {
                            Console.WriteLine("Digite qual tarefa você quer fazer agora:");
                            string tarefa = Console.ReadLine();

                            if (tarefa is null || tarefa.Trim() == "")
                            {
                                Console.WriteLine("Tarefa sem valor!. Digite qualquer tecla para refazer...");
                                Console.ReadKey();
                                continue;
                            }

                            Tarefas[repetir] = tarefa;
                            Console.Clear();

                            string resposta = "";

                            Console.WriteLine("Você quer adicionar mais tarefas?(sim/não): ");
                            resposta = Console.ReadLine();
                            Console.Clear();

                            if (resposta.ToLower() != "sim")
                            {
                                Console.WriteLine("Indo para menu principal, digite qualquer tecla...");
                                Console.ReadKey();
                                break;
                            }
                        }
                        break;


                    case 2:
                        int posicao = 1;

                        foreach (string tarefa in Tarefas)
                        {
                            if (!(tarefa is null))
                            {
                                Console.WriteLine($"{posicao}° - {tarefa}");
                                posicao++;
                            }
                        }
                        Console.ReadKey();
                        break;

                    case 3:
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Obrigado por vir até aqui! :)");
                        Console.ResetColor();
                        Console.ReadKey();
                        Console.Clear();
                        continuar = false;
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opcão Invalida!");
                        Console.ResetColor();
                        break;
                }
            }
        }
    }
}

