using projet_com_crud.Models;

Console.Clear();

bool g = true;
CRUD database = new CRUD();
while (g)
{
    Console.WriteLine("CRUD - Pessoas");
    Console.WriteLine("1 - Criar pessoa");
    Console.WriteLine("2 - Exibir pessoas");
    Console.WriteLine("3 - Ler pessoa");
    Console.WriteLine("4 - Deletar pessoa");
    Console.WriteLine("5 - Atualizar pessoa");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");
    string option = Console.ReadLine()!;
    Console.Clear();
    switch (option)
    {
        case "1":
            database.Create();
            break;
        case "2":
            database.Display();
            break;
        case "3":
            Console.Write("Insira o id da pessoa que deseja ler: ");
            string idRead = Console.ReadLine()!;
            database.Read(idRead);
            break;
        case "4":
            Console.Write("Insira o id da pessoa que deseja deletar: ");
            string idDelete = Console.ReadLine()!;
            database.Delete(idDelete);
            break;
        case "5":
            Console.Write("Insira o id da pessoa que deseja atualizar: ");
            string idUpdate = Console.ReadLine()!;
            Console.Write("Insira o atributo que deseja atualizar: ");
            string attribute = Console.ReadLine()!.ToLower();
            database.Update(idUpdate, attribute);
            break;
        case "0":
            g = false;
            break;
        default:
            Console.WriteLine("Opção inválida, tente novamente.");
            Console.Clear();
            break;
    }
}

