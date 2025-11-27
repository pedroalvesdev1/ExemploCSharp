using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploIfidade
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Exemplo de if(condicional) simples");

            Console.WriteLine("Digite sua idade:");
            int idade = Convert.ToInt32(Console.ReadLine());

            if (idade > 10)
            {
                Console.WriteLine("Você pode assistir esse filme, depois da lista de tarefas do fessor");
            }
        }
    }
}
