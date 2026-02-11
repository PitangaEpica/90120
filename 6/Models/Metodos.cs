using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _6.Models
{
    public class Metodos : Valores
    {
        public void Num1Query()
        {
            Console.WriteLine("Digite o primeiro número:");
            Num1 = int.Parse(Console.ReadLine()!);
        }
        public void IsPrime()
        {
            bool isPrime = true;
            if (Num1 <= 1)
            {
                isPrime = false;
            }
            else
            {
                for (int i = 2; i <= Num1 / 2; i++)
                {
                    if (Num1 % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
            }
            Console.WriteLine($"O número {Num1} é primo? {isPrime}");
        }
        public void Num2Query()
        {
            Console.WriteLine("Digite o segundo número:");
            Num2 = int.Parse(Console.ReadLine()!);
        }
        public void Factorial()
        {
            int factorial = 1;
            for (int i = 1; i <= Num2; i++)
            {
                factorial *= i;
            }
            Console.WriteLine($"O fatorial de {Num2} é: {factorial}");
        }
        public void Password()
        {
            string password = "12345";
            int counter = 0;
            while (counter < 3)
            {
                Console.WriteLine("Digite a senha:");
                string input = Console.ReadLine()!;
                if (input == password)
                {
                    Console.WriteLine("Senha correta!");
                    counter = 3;
                }
                else
                {
                    if (counter == 2)
                    {
                        Console.WriteLine("Número máximo de tentativas atingido. Acesso bloqueado.");
                        break;
                    }
                    Console.WriteLine("Senha incorreta!");
                }
                counter++;
            }
        }
        public void SaldoQuery()
        {
            Console.WriteLine("Digite o saldo:");
            Saldo = double.Parse(Console.ReadLine()!);
        }
        public void Saque()
        {
            if (Saldo > 0)
            {
                Console.WriteLine("Digite o valor do saque:");
                double saque = double.Parse(Console.ReadLine()!);
                if (saque <= Saldo)
                {
                    Saldo -= saque;
                    Console.WriteLine($"Saque realizado com sucesso! Saldo restante: {Saldo}");
                }
                else
                {
                    Console.WriteLine("Saldo insuficiente para realizar o saque.");
                }
            }
            else
            {
                Console.WriteLine("Saldo insuficiente para realizar o saque.");
            }
        }
        public void Num3Query()
        {
            Num3 = new List<double>();
            bool cVar = true;
            while (cVar)
            {
                Console.WriteLine("Digite o numero a adicionar ao array (0 para parar)");
                double num = double.Parse(Console.ReadLine()!);
                if (num == 0)
                {
                    cVar = false;
                }
                else
                {
                    Num3.Add(num);
                }
            }
        }

        public void LargestNumber()
        {
            Console.WriteLine("O maior número do array é: " + Num3!.Max());
        }
    }
}