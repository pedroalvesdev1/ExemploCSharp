using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploBreakFor
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exemplo do for junto ao break");

            for (int contador = 1; contador <= 100; contador++) 
            {
                Console.WriteLine(contador);
                if (contador == 70)
                {
                    break;
                }
            }
        }
    }
}
