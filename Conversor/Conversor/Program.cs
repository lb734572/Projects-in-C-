using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conversor
{
    class Program
    {

        static void ExibirMenu()
        {
            Console.WriteLine("============= MENU PRINCIPAL =============");
            Console.WriteLine("|    1 - Converter Temperatura (C°/ F°)  |");
            Console.WriteLine("|    2 - Converter Distância (Km / Mi)   |");
            Console.WriteLine("|    3 - Converter Peso (Kg / G)         |");
            Console.WriteLine("|    4 - Sair                            |");
            Console.WriteLine("|========================================|");
            Console.WriteLine("|Escolha uma opção:                      |");
        }

        static double FuncaoTemperatura()
        {

            Console.WriteLine("============ MENU TEMPERATURA ============");
            Console.WriteLine("|    1 - C° -> F°                        |");
            Console.WriteLine("|    2 - F° -> C°                        |");
            Console.WriteLine("|========================================|");
            Console.WriteLine("|Escolha uma opção:                      |");
            double.TryParse(Console.ReadLine(), out double resposta);
            Console.Clear();

            if (resposta == 1)
            {
                Console.WriteLine("Digite a temperatura(C°): ");
                double.TryParse(Console.ReadLine(), out double TempC);
                Console.Clear();

                double Celseus = (9/5) * TempC + 32;

                Console.WriteLine($"A temperatura em F° é: {Celseus:f2}");
                Console.ReadKey();
                Console.Clear();
            }
            else if (resposta == 2)
            {
                Console.WriteLine("Digite a temparatura(F°): ");
                double.TryParse(Console.ReadLine(), out double TempF);
                Console.Clear();

                double Fahrenheit = (9/5)*(TempF - 32) ;

                Console.WriteLine($"A tempetura em C° é: {Fahrenheit}");
                Console.ReadKey();
                Console.Clear();
            }

            return resposta;
        }

        static double FuncaoDistancia()
        {
            Console.WriteLine("============= MENU DISTÂNCIA =============");
            Console.WriteLine("|    1 - Km -> M                         |");
            Console.WriteLine("|    2 - M -> Km                         |");
            Console.WriteLine("|========================================|");
            Console.WriteLine("|Escolha uma opção:                      |");
            double.TryParse(Console.ReadLine(), out double resposta);
            Console.Clear();

            if (resposta == 1)
            {
                Console.WriteLine("Digite a distância(Km): ");
                double.TryParse(Console.ReadLine(), out double km);
                Console.Clear();

                double milhas = km * 0.621371;

                Console.WriteLine($"A distância em M é: {milhas:f2}");
                Console.ReadKey();
            }
            else if (resposta == 2)
            {
                Console.WriteLine("Digite a distância(M): ");
                double.TryParse(Console.ReadLine(), out double milhas);
                Console.Clear();

                double km = milhas / 1000;

                Console.WriteLine($"A distância em KM é: {km:f1}");
                Console.ReadKey();
                Console.Clear();
            }

            return resposta;
        }

        static double FuncaoPeso()
        {
            Console.WriteLine("============= MENU DISTÂNCIA =============");
            Console.WriteLine("|    1 - Kg -> G                         |");
            Console.WriteLine("|    2 - G -> Kg                         |");
            Console.WriteLine("|========================================|");
            Console.WriteLine("|Escolha uma opção:                      |");
            double.TryParse(Console.ReadLine(), out double resposta);
            Console.Clear();

            if (resposta == 1)
            {
                Console.WriteLine("Digite o peso(Kg): ");
                double.TryParse(Console.ReadLine(), out double kg);
                Console.Clear();

                double g = kg * 1000;

                Console.WriteLine($"O peso em G é: {g}");
                Console.ReadKey();
                Console.Clear();
            }
            else if (resposta == 2)
            {
                Console.WriteLine("Digite o peso(G): ");
                double.TryParse(Console.ReadLine(), out double g);
                Console.Clear();

                double kg = g / 1000;

                Console.WriteLine($"O peso em G é: {kg}");
                Console.ReadKey();
                Console.Clear();
            }

            return resposta;
        }

        static void Main(string[] args)
        {
            bool continuar = true;

            while (continuar)
            {
                ExibirMenu();
                int.TryParse(Console.ReadLine(), out int resposta);
                Console.Clear();

                switch (resposta)
                {
                    case 1:
                        FuncaoTemperatura();
                        break;

                    case 2:
                        FuncaoDistancia();
                        break;

                    case 3:
                        FuncaoPeso();
                        break;

                    case 4:
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Obrigado pela atenção!");
                        Console.ResetColor();                    
                        Console.ReadKey();
                        Console.Clear();
                        continuar = false;
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opção Invalida!, Apenas números.");
                        Console.ResetColor();

                        break;
                }
            }
        }
    }
}