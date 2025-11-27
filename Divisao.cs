using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class Divisao
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Divisão\n");

            Console.WriteLine("Digite o 1° número:");
            double numero1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Digite o 2° número:");
            double numero2 = Convert.ToDouble(Console.ReadLine());

            double divisao = numero1 / numero2;

            Console.WriteLine($"A divisão dos número é: {divisao}");
        }
    }
}
