using System;

namespace ExemplosCSharp
{
    internal class ExemploBreak
    {
        public static void Main(string[] args)
        {
            for (int contadora = 0; contadora < 10;contadora++)
            {
                if (contadora == 4)
                {
                    break;
                }
                Console.WriteLine(contadora);
            }
        }
    }
}