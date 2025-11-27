using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploBreakWhile
    {
        public static void Main(string  [] args)
        {
            Console.WriteLine("Break no While Loop");

            int contador = 1;

            while (contador < 10)
            {
                Console.WriteLine(contador);
                contador = contador + 1;

                if (contador == 5)
                {
                    break;
                }
            }
        }
    }
}
