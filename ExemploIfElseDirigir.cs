using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploIfElseDirigir
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exemplo de estrutura condicional composta (if, else)\n");

            Console.WriteLine("Digite sua idade:");
            int idade = Convert.ToInt32(Console.ReadLine());

            if (idade > 17)
            {
                Console.WriteLine("\nVocê pode tirar a carteira de motorista.");
            }
            else
            {
                Console.WriteLine("\nVocê não pode tirar a carteira de motorista.");
            }
        } 
    }
}
