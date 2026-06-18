using System;
using System.Collections.Generic;

class Program
{
    static string senhaCorreta = "2405";
    static string senhaPix = "1234";
    static double saldo = 0;

    class Transacao
    {
        public string Mensagem { get; set; }
        public ConsoleColor Cor { get; set; }
    }

    static List<Transacao> extrato = new List<Transacao>();


    //  MÉTODOS DE CORES

    static void erro(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(msg);
        Console.ResetColor();
    }

    static void sucesso(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(msg);
        Console.ResetColor();
    }


    //  LOGIN 

    static bool login(string senha)
    {
        if (senha == senhaCorreta)
        {
            sucesso("Login realizado com sucesso!");
            return true;
        }

        erro("Senha incorreta!");
        return false;
    }


    // DEPÓSITO

    static void depositar(double valor)
    {
        string horario = DateTime.Now.ToString("HH:mm");

        if (valor > 0)
        {
            saldo += valor;

            sucesso($"Depósito de R${valor:f2} realizado com sucesso!");

            extrato.Add(new Transacao
            {
                Mensagem = $"[{horario}] Depósito de R${valor:f2}",
                Cor = ConsoleColor.Green
            });
        }
        else
        {
            erro("Valor inválido para depósito!");

            extrato.Add(new Transacao
            {
                Mensagem = $"[{horario}] Depósito inválido de R${valor:f2}",
                Cor = ConsoleColor.Red
            });
        }
    }


    // SAQUE

    static void sacar(double valor)
    {
        string horario = DateTime.Now.ToString("HH:mm");

        if (valor <= 0)
        {
            erro("Valor inválido!");
            return;
        }

        if (saldo >= valor)
        {
            saldo -= valor;

            sucesso($"Saque de R${valor:f2} realizado com sucesso!");

            extrato.Add(new Transacao
            {
                Mensagem = $"[{horario}] Saque de R${valor:f2}",
                Cor = ConsoleColor.Green
            });
        }
        else
        {
            erro("Saldo insuficiente!");

            extrato.Add(new Transacao
            {
                Mensagem = $"[{horario}] Saque NEGADO de R${valor:f2}",
                Cor = ConsoleColor.Red
            });
        }
    }


    //  PIX 

    static void fazerPix(string destino, double valor)
    {
        string horario = DateTime.Now.ToString("HH:mm");

        if (valor <= 0)
        {
            erro("Valor inválido!");

            extrato.Add(new Transacao
            {
                Mensagem = $"[{horario}] PIX NEGADO - Valor inválido",
                Cor = ConsoleColor.Red
            });

            return;
        }

        if (saldo >= valor)
        {
            saldo -= valor;

            sucesso($"PIX de R${valor:f2} enviado para {destino}");

            extrato.Add(new Transacao
            {
                Mensagem = $"[{horario}] PIX para {destino} - R${valor:f2}",
                Cor = ConsoleColor.Cyan
            });
        }
        else
        {
            erro("Saldo insuficiente!");

            extrato.Add(new Transacao
            {
                Mensagem = $"[{horario}] PIX NEGADO - Saldo insuficiente",
                Cor = ConsoleColor.Red
            });
        }
    }


    //  VER SALDO 

    static void verSaldo()
    {
        if (saldo > 0)
            Console.ForegroundColor = ConsoleColor.Green;
        else
            Console.ForegroundColor = ConsoleColor.Red;

        Console.WriteLine($"Saldo atual: R${saldo:f2}");

        Console.ResetColor();
    }


    //  EXTRATO 

    static void verExtrato()
    {
        Console.WriteLine("\n===== EXTRATO =====");

        if (extrato.Count == 0)
        {
            Console.WriteLine("Nenhuma movimentação encontrada.");
            return;
        }

        foreach (var item in extrato)
        {
            Console.ForegroundColor = item.Cor;
            Console.WriteLine(item.Mensagem);
            Console.ResetColor();
        }
    }


    //  MENU 

    static void menu()
    {
        Console.WriteLine("\n===== MENU =====");
        Console.WriteLine("1 - Depositar");
        Console.WriteLine("2 - Sacar");
        Console.WriteLine("3 - Ver saldo");
        Console.WriteLine("4 - Ver extrato");
        Console.WriteLine("5 - Fazer PIX");
        Console.WriteLine("6 - Sair");
    }


    //  MAIN 

    static void Main(string[] args)
    {
        Console.WriteLine("=== SISTEMA BANCÁRIO ===");

        Console.Write("Digite a senha: ");
        string senha = Console.ReadLine();

        if (!login(senha))
        {
            Console.WriteLine("Encerrando sistema...");
            Console.ReadKey();
            return;
        }

        sucesso("Bem vindo ao Banco!");
        Console.ReadKey();

        int opcao = 0;

        while (opcao != 6)
        {
            Console.Clear();

            menu();

            Console.Write("\nEscolha uma opção: ");
            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out opcao))
            {
                erro("Opção inválida!");
                Console.ReadKey();
                continue;
            }

            Console.Clear();

            switch (opcao)
            {
                // DEPÓSITO

                case 1:

                    Console.Write("Digite sua senha: ");
                    string senhaDeposito = Console.ReadLine();

                    if (senhaDeposito != senhaCorreta)
                    {
                        erro("Senha incorreta!");
                        Console.ReadKey();
                        break;
                    }

                    Console.Write("Digite o valor do depósito: ");

                    if (double.TryParse(Console.ReadLine(), out double dep))
                    {
                        depositar(dep);
                    }
                    else
                    {
                        erro("Valor inválido!");
                    }

                    Console.ReadKey();
                    break;


                // SAQUE

                case 2:

                    Console.Write("Digite sua senha: ");
                    string senhaSaque = Console.ReadLine();

                    if (senhaSaque != senhaCorreta)
                    {
                        erro("Senha incorreta!");
                        Console.ReadKey();
                        break;
                    }

                    Console.Write("Digite o valor do saque: ");

                    if (double.TryParse(Console.ReadLine(), out double saq))
                    {
                        sacar(saq);
                    }
                    else
                    {
                        erro("Valor inválido!");
                    }

                    Console.ReadKey();
                    break;


                // VER SALDO

                case 3:

                    verSaldo();
                    Console.ReadKey();
                    break;


                // VER EXTRATO

                case 4:

                    verExtrato();
                    Console.ReadKey();
                    break;


                // PIX

                case 5:

                    Console.Write("Digite sua senha PIX: ");
                    string senhaDoPix = Console.ReadLine();

                    if (senhaDoPix != senhaPix)
                    {
                        erro("Senha PIX incorreta!");
                        Console.ReadKey();
                        break;
                    }

                    Console.Write("Digite o destinatário do PIX: ");
                    string destino = Console.ReadLine();

                    Console.Write("Digite o valor do PIX: ");

                    if (double.TryParse(Console.ReadLine(), out double valorPix))
                    {
                        fazerPix(destino, valorPix);
                    }
                    else
                    {
                        erro("Valor inválido!");
                    }

                    Console.ReadKey();
                    break;


                // SAIR 

                case 6:

                    Console.WriteLine("Foi bom ter você conosco. Volte novamente!");
                    break;


                // OPÇÃO INVÁLIDA

                default:

                    erro("Opção inválida!");
                    Console.ReadKey();
                    break;
            }
        }
    }
}