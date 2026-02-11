using _5.Models;

Metodos instance = new Metodos();
instance.Query(); 
Console.WriteLine($"Soma: {instance.Soma()}");
Console.WriteLine($"Média: {instance.Media()}");
Console.WriteLine($"Maior: {instance.Maior()}");
instance.IdadesQuery();
Console.WriteLine($"Média das idades: {instance.IdadesMedia()}");
instance.NumbersQuery();
instance.QuantosParesEImpares();