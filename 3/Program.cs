using _3.Models;

bool cVar = true;
Metodos instance = new Metodos();
while (cVar)
{
    Console.WriteLine("Digite qual ação quer realizar");
    Console.WriteLine("(1) Contar de 1 a 10");
    Console.WriteLine("(2) Pares de 0 a 50");
    Console.WriteLine("(3) Escolher um número para mostrar a tabuada");
    Console.WriteLine("(4) Somador");
    Console.WriteLine("(5) Contar positivos");
    string? g = Console.ReadLine();
    if (g == "1")
    {
        instance.oneToTen();
        cVar = false;
    }
    else if (g == "2")
    {
        instance.evenToFifty();
        cVar = false;
    }
    else if (g == "3")
    {
        instance.Tabuada();
        cVar = false;
    }
    else if (g == "4")
    {
        instance.Somador();
        cVar = false;
    }
    else if (g == "5")
    {
        cVar = false;
        instance.QuantosPositivos();
    }
    else
    {
        Console.WriteLine("Opção invalida.");
    }
}
