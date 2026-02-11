using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace triangulo.Models
{
    public class Methods:Numbers
    {
        public void Query()
        {
            Console.Write("Digite o valor do lado A: ");
            A = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite o valor do lado B: ");
            B = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite o valor do lado C: ");
            C = Convert.ToDouble(Console.ReadLine());
            if(A < B + C && B < A + C && C < A + B)
            {
                Console.WriteLine("Os valores formam um triângulo.");
                Console.WriteLine(" ");
            }
            else
            {
                Console.WriteLine("Os valores não formam um triângulo.");
                Console.WriteLine(" ");
                Query();
            }
        }
        public double Area()
        {
            double p = (A + B + C) / 2;
            double area = Math.Sqrt(p * (p - A) * (p - B) * (p - C));
            return area;
        }
    }
}