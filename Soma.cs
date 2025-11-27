using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class Soma
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa de Soma");

            Console.WriteLine("Digite o 1° número:");
            int numero01 =  Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o 2° número:");
            int numero02 = Convert.ToInt32(Console.ReadLine());

            int soma = numero01 + numero02;

            Console.WriteLine($"A soma dos números é igual a: {soma}");
        } 
    }
}