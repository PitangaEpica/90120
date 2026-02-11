using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace _1.Models
{
    public class Methods:Numbers
    {
        public void Query1()
        {
            Console.Write("Digite o valor de X: ");
            X = double.Parse(Console.ReadLine()!);
            Console.Write("Digite o valor de Y: ");
            Y = double.Parse(Console.ReadLine()!);
        }
        public void Operate()
        {
            Console.WriteLine("A soma de X e Y é: " + (X + Y));
            Console.WriteLine("A subtração de X e Y é: " + (X  - Y));
            Console.WriteLine("A multiplicação de X e Y é: " + (X * Y));
            if (Y != 0)
            {
                Console.WriteLine("A divisão de X e Y é: " + (X / Y));
            }
            else
            {
                Console.WriteLine("Não é possível dividir por zero.");
            }
        }
        public void Query2()
        {
            Console.Write("Digite o valor de Z: ");
            Z = double.Parse(Console.ReadLine()!);
        }
        public void DoubleAndTriple()
        {
            Console.WriteLine("O dobro de Z é: " + (Z * 2));
            Console.WriteLine("O triplo de Z é: " + (Z * 3));
        }
        public void QueryName()
        {
            Console.Write("Digite o nome: ");
            Nome = Console.ReadLine();
        }
        public void Greet()
        {
            Console.WriteLine("Olá, " + Nome + "!");
        }
        public void QueryAge()
        {
            Console.Write("Digite a idade: ");
            Idade = int.Parse(Console.ReadLine()!);
        }
        public void Hahacopilotnaovaisaberoqueeuquerofazer()
        {
            Console.WriteLine("Você terá " + (Idade + 10) + " anos em 10 anos.");
        }
    }
}