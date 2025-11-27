using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploFor
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exemplo For C#\n");

            Console.WriteLine("Digite até que número eu mostre:");
            int numero = int.Parse(Console.ReadLine());

            for(int contador = 1; contador <= numero; contador++)
            {
                Console.WriteLine($"{contador}");
            }
            
        }
    }
}
