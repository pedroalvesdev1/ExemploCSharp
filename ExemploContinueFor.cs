using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploContinueFor
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exemplo de Continue junto ao For");

            for (int contador = 1; contador <= 10; contador++)
            {
                if (contador == 7)
                {
                    continue;
                }

                Console.WriteLine($"{contador}");

            }
        }
    }
}
