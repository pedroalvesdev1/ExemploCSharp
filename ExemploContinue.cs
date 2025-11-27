using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploContinue
    {
        public static void Main(string[] args)
        {
            for (int contadora = 0; contadora < 10; contadora++)
            {
                if (contadora == 4)
                {
                    continue;
                }
                Console.WriteLine(contadora);
            }
        }
    }
}
