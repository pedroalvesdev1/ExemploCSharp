using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploContinueWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Continue no While Loop");

            int contador = 1;

            while(contador <= 10)
            {
                if (contador == 9)
                {
                    continue;
                }
                Console.WriteLine(contador);
                contador++;
            }
        }
    }
}
