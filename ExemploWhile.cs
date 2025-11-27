using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Digite até número deseja visualizar: ");
            int numero = int.Parse(Console.ReadLine());
            int contador = 1;

            while (contador <=   numero)
            {
                Console.WriteLine(contador);
                contador = contador + 1;
            }
        }
    }
}
