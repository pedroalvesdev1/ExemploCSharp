using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploIf
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Digite um número: ");
            int numero = int.Parse(Console.ReadLine());

            if (numero < 10)
            {
                Console.WriteLine($"O número digitado foi: {numero}");
                Console.WriteLine("O número digitado é menor que 10");
            }
        }
    }
}
