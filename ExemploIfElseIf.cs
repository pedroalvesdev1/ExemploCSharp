using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploIfElseIf
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Digite um número:");
            int numero = int.Parse(Console.ReadLine());

            Console.WriteLine($"O número digitado foi: {numero}");

            if (numero < 10) // 1° teste
            {
                Console.WriteLine("O número é menor que 10");
            }
            else if (numero == 10) // 2° teste
            {
                Console.WriteLine("O número é igual à 10");
            }
            else
            {
                Console.WriteLine("O número é maior que 10");
            }
        }
    }
}
