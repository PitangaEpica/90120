using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _3.Models
{
    public class Metodos
    {
        public void oneToTen()
        {
            for (int i = 1; i < 11; i++)
            {
                Console.WriteLine(i);
            }
        }
        public void evenToFifty()
        {
            for (int i = 0; i <= 50; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
        public void Tabuada()
        {
            Console.Write("Digite um número para ver a tabuada: ");
            string? n = Console.ReadLine();
            bool pkads = false;
            int number;
            pkads = int.TryParse(n, out number);
            if (pkads)
            {
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine(i * number);
                }
            }
            else
            {
                Console.WriteLine("Não é um número");
                Tabuada();
            }

        }
        public void Somador()
        {
            Console.WriteLine("Digite números para somar. Para parar, digite 'pare'");
            int f = 0;
            int k;
            bool klop = true;
            do
            {
                Console.Write(">");
                string? g = Console.ReadLine();
                if (g == "pare")
                {
                    klop = false;
                }
                else
                {
                    if (int.TryParse(g, out k))
                    {
                        f = f + k;
                    }
                    else
                    {
                        Console.WriteLine("Digita um número, baitola");
                    }
                }
            } while (klop);
            Console.WriteLine("O valor da soma é " + f);
        }

        public void QuantosPositivos()
        {
            int[] numeros = new int[5];
            for (int i = 0; i < 5; i++)
            {
                Console.Write("Digite um número: ");
                numeros[i] = int.Parse(Console.ReadLine()!);
            }
            for (int i = numeros.Length; i > 0; i--)
            {
                if (numeros[i-1] >= 0)
                {
                    Console.WriteLine(numeros[i-1]);
                }
            }
        }
    }
}