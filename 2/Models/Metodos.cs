using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _2.Models
{
    public class Metodos:Numeros
    {
        public void Query()
        {
            Console.Write("Digite seu número da sorte: ");
            A = double.Parse(Console.ReadLine()!);
            Console.Write("Digite seu o seu ano de nascença: ");
            B = double.Parse(Console.ReadLine()!);
            Console.Write("Digite sua nota: ");
            Nota = double.Parse(Console.ReadLine()!);
            Console.Write("Digite sua idade: ");
            Idade = int.Parse(Console.ReadLine()!);
        }
        public void Rodaroda()
        {
            if (A % 2 == 0)
            {
                Console.WriteLine(A+" é par");
            }
            else
            {
                Console.WriteLine(A+" é ímpar");
            }
            if (A > B)
            {
                Console.WriteLine(A+" é maior que "+B);
            }
            else if (A < B)
            {
                Console.WriteLine(B+" é maior que "+A);
            }
            else
            {
                Console.WriteLine(B+" é igual a "+A);
            }
            if (Nota >= 7)
            {
                Console.WriteLine("Você está Aprovado pela nota "+Nota);
            }
            else
            {
                Console.WriteLine("Você está reprovado pela nota "+Nota);
            }
            if (Idade < 18)
            {
                Console.WriteLine("Você é menor de idade");
            }
            else if (Idade >= 18 && Idade < 60)
            {
                Console.WriteLine("Você é adulto");
            }
            else if (Idade >= 60)
            {
                Console.WriteLine("Você é idoso");
            }
        }
    }
}