using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemplosCSharp
{
    internal class ExemploSwitchCaseJunkbox
    {
        public static string formatarListaDeMusicas(string[] lista)
        {
            // Essa função serve para que a lista seja feita de forma automatizada
            int quantidade = lista.Count();
            string[] formatado = new string[quantidade];
            for (int i = 0; i < quantidade; i++) formatado[i] = $"[{i + 1}] {lista[i]}";
            return String.Join("\n", formatado);
        }

        public static void Main(string[] args)
        {
            Console.WriteLine("------| Ouçanmo Musga |------");
            Console.WriteLine("Escolha estilo musical");
            string[] estilosMusicais = { "MPB", "K-POP", "Rock" };
            Console.WriteLine(formatarListaDeMusicas(estilosMusicais));
            int estiloMusical = Convert.ToInt32(Console.ReadLine());

            switch (estiloMusical)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("------| MPB |------\n");
                    string[] cantoreMpb = { "Djavan", "Ana Carolina", "Tim Maia", "Lulu Santos", "João Gomes" };
                    Console.WriteLine(formatarListaDeMusicas(cantoreMpb));
                    int escolhaCantorBandaMpb = Convert.ToInt32(Console.ReadLine());
                    Console.Clear();

                    switch (escolhaCantorBandaMpb)
                    {
                        case 1:
                            Console.WriteLine("-----| Escolha a música: |-----");
                            string[] musicasDjavan = { "Oceano", "Samurai", "Se...", "Lilás", "Eu te devoro" };
                            Console.WriteLine(formatarListaDeMusicas(musicasDjavan));
                            int musicaEscolhida = Convert.ToInt32(Console.ReadLine());
                            break;

                        case 2:
                            Console.WriteLine("----| Escolha a música: |----");
                            string[] musicasAnaCarolina = { "Garganta", "E isso aí", "Quem de nós dois?", "Combustivel", "Rosas" };
                            Console.WriteLine(formatarListaDeMusicas(musicasAnaCarolina));
                            break;

                        case 3:
                            Console.WriteLine("-----| Escolha a música: |-----");
                            string[] musicasTimMaia = { "Acenda o farol", "Gostava tnto de você", "Descobridor dos sete Mares", "Me dê motivo", "Ela partiu" };
                            Console.WriteLine(formatarListaDeMusicas(musicasTimMaia));
                            break;

                        case 4:
                            Console.WriteLine("----| Escolha a música: |----");
                            string[] musicasLuluSantos = { "Como uma onda", "Sereia", "Derepente California", "Um certo alguem", "Toda forma de amor" };
                            Console.WriteLine(formatarListaDeMusicas(musicasLuluSantos));
                            break;

                        case 5:
                            Console.WriteLine("----| Escolha a música: |----");
                            string[] musicasJoaoGomes = { "Dengo", "Pra que foi me apaixonar", "Meu cafofo", "Reencontro", "Eu tenho a senha", "Eu tenho a senha" };
                            Console.WriteLine(formatarListaDeMusicas(musicasJoaoGomes));
                            break;

                        default:
                            Console.WriteLine("Não a cantor/banda correspondente");
                            break;
                    }
                        break;

                case 2:
                    Console.Clear();
                    Console.WriteLine("-----| K-POP |-----\n");
                    string[] cantoresKpop = { "PSY", "Twice", "Stray Kids", "BTS", "Red velvet" };
                    Console.WriteLine(formatarListaDeMusicas(cantoresKpop));

                    int escolhaCantorBandaKpop = Convert.ToInt32(Console.ReadLine());

                    switch (escolhaCantorBandaKpop)
                    {
                        case 1:
                            Console.WriteLine($"-----| Músicas: {cantoresKpop[0]} |-----");
                            string[] musicasPsy = { "Gangnan style", "Daddy", "I luv it", "Gentleman", "New face" };
                            Console.WriteLine(formatarListaDeMusicas(musicasPsy));
                            break;

                        case 2:
                            Console.WriteLine($"----| Músicas: {cantoresKpop[1]} |-----");
                            string[] musicasTwice = { "feel special", "cry for me", "what is love", "signal", "this is for" };
                            Console.WriteLine(formatarListaDeMusicas(musicasTwice));
                            break;

                        case 3:
                            Console.WriteLine($"----| Músicas: {cantoresKpop[2]} |-----");
                            string[] musicasStrayKids = { "maniac", "god's menu", "chk chk boom", "thunderous", "back door" };
                            Console.WriteLine(formatarListaDeMusicas(musicasStrayKids));
                            break;

                        case 4:
                            Console.WriteLine($"----| Músicas: {cantoresKpop[3]} |-----");
                            string[] musicasBts = { "Blood Sweat & Tears", "IDOL", "No more Dream", "Whalien 52" , "Tomorrow" };
                            Console.WriteLine(formatarListaDeMusicas(musicasBts));
                            break;

                        case 5:
                            Console.WriteLine($"----| Músicas: {cantoresKpop[4]} |-----");
                            string[] musicasRedVelvet = { "Peek-A-Boo", "Underwater", "Psycho", "Russian Roulette", "Bad Boy" };
                            Console.WriteLine(formatarListaDeMusicas(musicasRedVelvet));
                            break;

                        default:
                            Console.WriteLine("Não exites lista correspondente.");
                            break;
                    }

                    break;

                case 3:
                    Console.Clear();
                    Console.WriteLine("-----| Rock |-----");
                    string[] cantoresRock = { "The cure", "Sleep token", "The Home Team", "Corpse", "Korn" };
                    Console.WriteLine(formatarListaDeMusicas(cantoresRock));

                    int escolhaCantorBandaRock = Convert.ToInt32(Console.ReadLine());

                    switch (escolhaCantorBandaRock)
                    {
                        case 1:
                            Console.WriteLine($"-----| Música: {cantoresRock[0]} |----");
                            string[] musicasTheCure = { "new order", "duran duran", "gorillaz", "nirvana", "bad brains" };
                            Console.WriteLine(formatarListaDeMusicas(musicasTheCure));
                            break;

                        case 2:
                            Console.WriteLine($"-----| Música:  {cantoresRock[1]} |----");
                            string[] musicasSleepToken = { "Granite", "Take Me Back To Eden", "Apparition", "DYWTYLM", "Provider" };
                            Console.WriteLine(formatarListaDeMusicas(musicasSleepToken));
                            break;
                        case 3:
                            Console.WriteLine($"-----| Música:  {cantoresRock[2]} |----");
                            string[] musicasTheHomeTeam = { "Brag", "Worthy", "Overtime", "Watching All Your Friends Get Rich", "Loud" };
                            Console.WriteLine(formatarListaDeMusicas(musicasTheHomeTeam));
                            break;
                        case 4:
                            Console.WriteLine($"-----| Música: {cantoresRock[3]} |----");
                            string[] musicasCorpse = { "Life Waster", "Code Mistake", "Hot Demon Bitches Near U!!!", "MISA MISA", "E-GIRLS ARE RUINNING MY LIFE!" };
                            Console.WriteLine(formatarListaDeMusicas(musicasCorpse));
                            break;
                        case 5:
                            Console.WriteLine($"-----| Música: {cantoresRock[4]} |----");
                            string[] musicasKorn = { "Korn", "Blind", "The Nothing", "Freak on a Leash", "Here U Stay" };
                            Console.WriteLine(formatarListaDeMusicas(musicasKorn));
                            break;
                    }

                    break;
            }


        }

    }
}
