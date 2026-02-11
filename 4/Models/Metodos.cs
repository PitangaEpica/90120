using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _4.Models
{
    public class Metodos:Numeros
    {
        public void diaDaSemana()
        {
            Console.Write("Digite um número de 1 a 7: ");
            string? g = Console.ReadLine();
            if(int.TryParse(g, out int temp)&&temp>=0&&temp<=7)
            {
                A = temp;
                switch(A){
                    case(1):
                    Console.WriteLine("Segunda");
                    break;
                    case(2):
                    Console.WriteLine("Terça");
                    break;
                    case(3):
                    Console.WriteLine("Quarta");
                    break;
                    case(4):
                    Console.WriteLine("Quinta");
                    break;
                    case(5):
                    Console.WriteLine("Sexta");
                    break;
                    case(6):
                    Console.WriteLine("Sabado");
                    break;
                    case(7):
                    Console.WriteLine("Domingo");
                    break;
                }
            }
            else
                {
                    Console.WriteLine("Somente numeros de 1 a 7!");
                    diaDaSemana();
                }
        }
        public void codigoDoProduto()
        {
            Console.WriteLine("Qual o codigo do produto (1 a 3)");
            string? g = Console.ReadLine();
            if(int.TryParse(g, out int temp)&&temp>=0&&temp<=3)
            {
                Codigo = temp;
                switch(Codigo){
                    case(1):
                    Console.WriteLine("Comida");
                    break;
                    case(2):
                    Console.WriteLine("Bebida");
                    break;
                    case(3):
                    Console.WriteLine("Remedio");
                    break;
                }
            }
            else
                {
                    Console.WriteLine("Somente numeros de 1 a 3!");
                    codigoDoProduto();
                }
        }
         public double Somar()
        {
            return X + Y;
        }
        public double Subtrair()
        {
            return X - Y;
        }
        public double Multiplicar()
        {
            return X*Y;
        }
        public double Dividir()
        {
            return X/Y;
        }
        public void Query()
        {
            Console.Write("Digite o primeiro número: ");
            X = double.Parse(Console.ReadLine()!);
            Console.Write("Digite o segundo número: ");
            Y = double.Parse(Console.ReadLine()!);
            Console.Write("Digite a operação que quer (+,-,*,/): ");
            string? operacao = Console.ReadLine();
            switch (operacao)
            {
                case "+":
                Console.WriteLine(X+"+"+Y+"="+Somar());
                break;
                case "-":
                Console.WriteLine(X+"-"+Y+"="+Subtrair());
                break;
                case "*":
                Console.WriteLine(X+"*"+Y+"="+Multiplicar());
                break;
                case "/":
                Console.WriteLine(X+"/"+Y+"="+Dividir());
                break;
                default:
                Console.WriteLine(operacao+" não é um símbolo válido");
                Query();
                break;


            }
        }
    }
}