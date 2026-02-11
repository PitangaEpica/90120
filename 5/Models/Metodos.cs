using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _5.Models
{
    public class Metodos:Numeros
    {
        public void Query()
        {
            Console.WriteLine("Digite os números separados por vírgula:");
            string? input = Console.ReadLine();
            Valores = input?.Split(',').Select(x=>double.Parse(x.Trim())).ToArray();
        }
        public double Soma()
        {
            if (Valores == null)
                return 0;
            return Valores.Sum();
        }
        public double Media()
        {
            if (Valores == null)
                return 0;
            return Valores.Average();
        }
        public double Maior()
        {
            if (Valores == null)
                return 0;
            return Valores.Max();
        }
        public void IdadesQuery()
        {
            Console.WriteLine("Digite as idades separadas por vírgula:");
            string? input = Console.ReadLine();
            Idades = input?.Split(',').Select(x=>int.Parse(x.Trim())).ToArray();
        }
        public double IdadesMedia()
        {
            if (Idades == null)
                return 0;
            return Idades.Average();
        }
        public void NumbersQuery()
        {
            Console.WriteLine("Digite os números inteiros separados por vírgula:");
            string? input = Console.ReadLine();
            Numbers = input?.Split(',').Select(x=>int.Parse(x.Trim())).ToArray();
        }
        public void QuantosParesEImpares()
        {
            int pares = 0;
            int impares = 0;

            foreach (var number in Numbers)
            {
                if (number % 2 == 0)
                    pares++;
                else
                    impares++;
            }
            Console.WriteLine($"Pares: {pares}, Ímpares: {impares}");
        }
    }
}