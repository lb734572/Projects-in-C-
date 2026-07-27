using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace SistemadeControledeEstoue
{
    class Program
    {
        static (List<string> nomes, List<int> quantidades, List<double> precos) CarregarDados(string caminho)
        {
            List<string> nomes = new List<string>();
            List<int> quantidades = new List<int>();
            List<double> precos = new List<double>();

            if (File.Exists(caminho))
            {

                Console.WriteLine("Dados carregados.");
                string[] linhas = File.ReadAllLines(caminho);
                foreach (string linha in linhas)
                {

                    string[] partes = linha.Split(';');
                    nomes.Add(partes[0]);
                    quantidades.Add(int.Parse(partes[1]));
                    precos.Add(double.Parse(partes[2]));

                    Console.WriteLine($"Nome: {partes[0]}");
                    Console.WriteLine($"Quantidade: {partes[1]}");
                    Console.WriteLine($"Preço: {partes[2]}");
                    Console.WriteLine("\n--------------------------------");

                }

                Console.WriteLine("Dados carregados.");
                Console.ReadKey();

            }

            else
            {

                Console.WriteLine("Nenhum arquivo encontrado. Começando estoque vazio.");
                Console.ReadKey();

            }

            return (nomes, quantidades, precos);
        }

        static void CadastrarProduto(List<string> nomes, List<int> quantidades, List<double> precos)
        {
            Console.WriteLine("========= Cadastro de Produto =========");
            Console.WriteLine("| Nome:                                 |");
            string nome = Console.ReadLine();

            Console.WriteLine("| Quantidade:                           |");
            bool quantidadeValida = int.TryParse(Console.ReadLine(), out int quantidade);

            Console.WriteLine("| Preço (R$):                           |");
            bool precoValido = double.TryParse(Console.ReadLine(), out double preco);
            Console.WriteLine("=========================================");
            Console.Clear();

            if (string.IsNullOrWhiteSpace(nome) || !quantidadeValida || !precoValido)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ops, ocorreu um erro no cadastro. Tente novamente!");
                Console.ResetColor();
                Console.ReadKey();

            }

            else
            {

                nomes.Add(nome);
                quantidades.Add(quantidade);
                precos.Add(preco);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Produto cadastrado com sucesso!");
                Console.ResetColor();
                Console.ReadKey();

            }
        }

        static (List<string>, List<int>, List<double>) Menuinicial()
        {
            List<string> nomes = new List<string>();
            List<int> quantidades = new List<int>();
            List<double> precos = new List<double>();
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("============ Importação de Arquivos =============");
                Console.WriteLine("| 1 - Iniciar Estoque (Arquivo Existente no PC) |");
                Console.WriteLine("| 2 - Começar Estoque Vazio                     |");
                Console.WriteLine("| 3 - Sair                                      |");
                Console.WriteLine("=================================================");
                Console.WriteLine("| Escolha uma opção:                            |");
                int.TryParse(Console.ReadLine(), out int opcao);

                Console.Clear();

                switch (opcao)
                {

                    case 1:

                        Console.WriteLine("Digite o caminho do arquivo: ");
                        string caminho = Console.ReadLine();
                        (nomes, quantidades, precos) = CarregarDados(caminho);

                        break;

                    case 2:

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Estoque vazio iniciado!");
                        Console.ResetColor();
                        Console.ReadKey();
                        Console.Clear();
                        continuar = false;

                        break;

                    case 3:

                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Saindo...");
                        Console.ResetColor();
                        Console.ReadKey();
                        continuar = false;

                        break;

                    default:

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opção inválida.");
                        Console.ResetColor();

                        break;
                }
            }
            return (nomes, quantidades, precos);
        }

        static void RegistrarEntrada(List<string> nomes, List<int> quantidades)
        {
            Console.WriteLine("Nome do Produto: ");
            string nome = Console.ReadLine();

            int indice = nomes.IndexOf(nome);

            if (indice == -1)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Produto fora de estoque!");
                Console.ResetColor();
                Console.ReadKey();
                return;

            }

            Console.WriteLine("Quantidade do Produto: ");
            bool valido = int.TryParse(Console.ReadLine(), out int quantidadeEntrada);

            if (!valido || quantidadeEntrada <= 0)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Quantidade de produto invalida!");
                Console.ResetColor();
                Console.ReadKey();
                return;

            }

            quantidades[indice] += quantidadeEntrada;
            Console.WriteLine($"Estoque atualizado com sucesso. Quantidade = {quantidades[indice]}");
            Console.ReadKey();
        }

        static void RegistrarSaida(List<string> nomes, List<int> quantidades)
        {
            Console.WriteLine("Nome do Produto: ");
            string nome = Console.ReadLine();

            int indice = nomes.IndexOf(nome);

            if (indice == -1)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Produto não encontrado!");
                Console.ResetColor();
                Console.ReadKey();
                return;

            }

            Console.WriteLine("Quantidade a retirar: ");
            bool valido = int.TryParse(Console.ReadLine(), out int quantidadeSaida);

            if (!valido || quantidadeSaida <= 0)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Quantidade inválida!");
                Console.ResetColor();
                Console.ReadKey();
                return;

            }

            if (quantidadeSaida > quantidades[indice])
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Estoque insuficiente!");
                Console.ResetColor();
                Console.ReadKey();
                return;

            }

            quantidades[indice] -= quantidadeSaida;
            Console.WriteLine($"Saída registrada. Quantidade = {quantidades[indice]}");
            Console.ReadKey();
        }

        static void ListarEstoque(List<string> nomes, List<int> quantidades, List<double> precos)
        {
            if (nomes.Count == 0)
            {

                Console.WriteLine("Nenhum produto cadastrado ainda.");
                Console.ReadKey();
                return;

            }

            for (int i = 0; i < nomes.Count; i++)
            {

                Console.WriteLine($"\nNome: {nomes[i]} | Quantidades: {quantidades[i]} | Preço(R$): {precos[i]}");

            }

            Console.ReadKey();
        }

        static void SalvarDados(List<string> nomes, List<int> quantidades, List<double> precos)
        {
            List<string> linhas = new List<string>();

            for (int i = 0; i < nomes.Count; i++)
            {

                string linha = nomes[i] + ";" + quantidades[i] + ";" + precos[i];
                linhas.Add(linha);

            }

            File.WriteAllLines("estoque.txt", linhas);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Dados salvos com sucesso em estoque.txt!");
            Console.ResetColor();
            Console.ReadKey();
        }

        static void MenuPrincipal(List<string> nomes, List<int> quantidades, List<double> precos)
        {
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("============ Menu Principal =============");
                Console.WriteLine("| 1 - Cadastrar Produto                  |");
                Console.WriteLine("| 2 - Registrar Entrada                  |");
                Console.WriteLine("| 3 - Registrar Saída                    |");
                Console.WriteLine("| 4 - Listar Estoque                     |");
                Console.WriteLine("| 5 - Sair                               |");
                Console.WriteLine("=========================================");
                int.TryParse(Console.ReadLine(), out int opcao);

                Console.Clear();

                switch (opcao)
                {
                    case 1:

                        CadastrarProduto(nomes, quantidades, precos);

                        break;

                    case 2:

                        RegistrarEntrada(nomes, quantidades);

                        break;

                    case 3:

                        RegistrarSaida(nomes, quantidades);

                        break;

                    case 4:

                        ListarEstoque(nomes, quantidades, precos);

                        break;

                    case 5:

                        SalvarDados(nomes, quantidades, precos);
                        continuar = false;

                        break;

                    default:

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opção inválida.");
                        Console.ResetColor();

                        break;
                }

                Console.Clear();
            }
        }

        static void Main(string[] args)
        {

            var (nomes, quantidades, precos) = Menuinicial();
            MenuPrincipal(nomes, quantidades, precos);

        }
    }
}