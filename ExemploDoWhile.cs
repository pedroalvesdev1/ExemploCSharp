using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploDoWhile
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Digite até que número seja impresso:");
            int numero = Convert.ToInt32(Console.ReadLine());

            int contador = 1;

            do
            {
                Console.WriteLine(contador);
                contador = contador + 1;

            } while (contador <= numero);
        }
    }
}
