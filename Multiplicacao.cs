using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class Multiplicacao
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Multiplicação\n");

            Console.WriteLine("Digite o 1° número:");
            int numero1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o 2° número:");
            int numero2 = Convert.ToInt32(Console.ReadLine());

            int multiplicacao = numero1 * numero2;

            Console.WriteLine($"A multiplicação dos número é: {multiplicacao}");

        }
    }
}
