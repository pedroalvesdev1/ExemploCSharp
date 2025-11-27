using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class Fibonacci
    {

        public static void Main(string[] args)
        {
            int atual = 1;
            int contador = 0;
            int sucessor = 1;
            int anterior = 0;
            do
            {
                Console.WriteLine(atual);

                anterior = atual;
                atual = sucessor;
                sucessor = atual + anterior;
                contador++;
            } while (contador < 16);
        }
    }
}
