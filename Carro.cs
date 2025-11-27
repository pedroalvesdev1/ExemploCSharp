using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class Carro
    {

        string marca = "Ford";
        string modelo = "Ka";
        string cor = "prata";
        string ano = "2025";

        public static void Main(string[] args)
        {

            Carro carroMiguel = new Carro();
            Carro carroNicole = new Carro();

            Console.WriteLine("A Marca do carro do Miguel é : " + carroMiguel.marca);
            Console.WriteLine("O Modelo do carro do Miguel é : " + carroMiguel.modelo);
            Console.WriteLine("A cor do carro do Miguel é : " + carroMiguel.cor);
            Console.WriteLine("O ano do carro do Miguel é : : " + carroMiguel.ano);

            carroNicole.marca = "Fiat";
            carroNicole.modelo = "Uno";
            carroNicole.cor = "Preto";
            carroNicole.ano = "95";
            Console.WriteLine("A Marca do carro da Nicole é : " + carroNicole.marca);
            Console.WriteLine("O Modelo do carro da Nicole é : " + carroNicole.modelo);
            Console.WriteLine("A cor do carro da Nicole é : " + carroNicole.cor);
            Console.WriteLine("O ano do carro da Nicole é : " + carroNicole.ano);

        }
    }
}