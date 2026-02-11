using triangulo.Models;

Methods triangulo1 = new Methods();
Methods triangulo2 = new Methods();
triangulo1.Query();
triangulo2.Query();

if(triangulo1.Area() > triangulo2.Area())
{
    Console.WriteLine("O triângulo 1 tem a maior área.");
}
else if (triangulo1.Area() < triangulo2.Area())
{
    Console.WriteLine("O triângulo 2 tem a maior área.");
}
else
{
    Console.WriteLine("Os triângulos têm a mesma área.");
}