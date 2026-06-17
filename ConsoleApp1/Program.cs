using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Olá digite seu nome: ");
            string nome = Console.ReadLine();

            Console.WriteLine($"Olá Sr.{nome}, oque Deseja fazer hj?:");
            Console.ReadKey();

        }
    }
}
