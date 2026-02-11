using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projet_com_crud.Models
{
    public class CRUD : Pessoas
    {
        List<Dictionary<string, object>> People = new();
        public void Create()
        {
            var objeto = new Dictionary<string, object>();
            objeto["Nome"] = "Null";
            objeto["Cpf"] = "Null";
            objeto["Telefone"] = "Null";
            objeto["Idade"] = "Null";
            objeto["Email"] = "Null";
            objeto["Altura"] = "Null";
            Console.Write("Insira o nome da pessoa: ");
            string nome = Console.ReadLine()!;
            if (nome == "")
            {
                Console.WriteLine("O nome não pode ser vazio, tente novamente.");
                return;
            }
            else
            {
                objeto["Nome"] = nome;
            }
            Console.Write("Insira o id da pessoa: ");
            string id = Console.ReadLine()!;
            if (id == "")
            {
                Console.WriteLine("O ID não pode ser vazio, tente novamente.");
                return;
            }
            else
            {
                objeto["Id"] = id;
            }
            Console.Write("Insira o CPF da pessoa: ");
            objeto["Cpf"] = Console.ReadLine()!;
            Console.Write("Insira a idade da pessoa: ");
            objeto["Idade"] = Console.ReadLine()!;
            Console.Write("Insira o e-mail da pessoa: ");
            objeto["Email"] = Console.ReadLine()!;
            Console.Write("Insira a altura da pessoa: ");
            objeto["Altura"] = Console.ReadLine()!;
            Console.WriteLine(" ");
            Console.Clear();
            Console.WriteLine("Pessoa " + objeto["Nome"] + " criada com sucesso!");
            People!.Add(objeto);
        }
        public void Display()
        {
            if (People.Count == 0)
            {
                Console.WriteLine("É necessário haver informações no sistema para acessá-las");
            }
            else
            {
                Console.WriteLine(" ");
                Console.WriteLine("Há " + People.Count + " pessoas no sistema: ");
                Console.WriteLine(" ");
                for (int i = 0; i < People.Count; i++)
                {
                    Console.WriteLine((i + 1) + "→ Nome: " + People[i]["Nome"] + " ID: " + People[i]["Id"]);
                }
                Console.WriteLine(" ");

            }
        }
        public void Read(string id)
        {
            if (People.Count == 0)
            {
                Console.WriteLine("É necessário haver informações no sistema para acessá-las");
                return;
            }
            for (int i = 0; i < People.Count; i++)
            {
                if (Convert.ToString(People[i]["Id"]) == id)
                {
                    Console.WriteLine("Nome da pessoa: " + People[i]["Nome"]);
                    Console.WriteLine("Id da pessoa: " + People[i]["Id"]);
                    Console.WriteLine("CPF da pessoa: " + People[i]["Cpf"]);
                    Console.WriteLine("Idade da pessoa: " + People[i]["Idade"]);
                    Console.WriteLine("E-mail da pessoa: " + People[i]["Email"]);
                    Console.WriteLine("Altura da pessoa: " + People[i]["Altura"]);
                }
            }
        }
        public void Update(string id, string attribute)
        {
            int p = 0;
            if (People.Count == 0)
            {
                Console.WriteLine("É necessário haver informações no sistema para acessá-las");
                return;
            }
            for (int i = 0; i < People.Count; i++)
            {
                if (Convert.ToString(People[i]["Id"]) == id)
                {
                    p = i;
                    switch (attribute)
                    {
                        case "nome":
                            Console.Write("Insira o novo nome da pessoa: ");
                            People[i]["Nome"] = Console.ReadLine()!;
                            break;
                        case "id":
                            Console.Write("Insira o novo ID da pessoa: ");
                            People[i]["Id"] = Console.ReadLine()!;
                            break;
                        case "cpf":
                            Console.Write("Insira o novo CPF da pessoa: ");
                            People[i]["Cpf"] = Console.ReadLine()!;
                            break;
                        case "telefone":
                            Console.Write("Insira o novo telefone da pessoa: ");
                            People[i]["Telefone"] = Console.ReadLine()!;
                            break;
                        case "idade":
                            Console.Write("Insira a nova idade da pessoa: ");
                            People[i]["Idade"] = Console.ReadLine()!;
                            break;
                        case "email":
                            Console.Write("Insira o novo e-mail da pessoa: ");
                            People[i]["Email"] = Console.ReadLine()!;
                            break;
                        case "altura":
                            Console.Write("Insira a nova altura da pessoa: ");
                            People[i]["Altura"] = Console.ReadLine()!;
                            break;
                    }
                }
            }
            Console.Clear();
            Console.WriteLine("Pessoa " + People[p]["Nome"] + " atualizada com sucesso!");
        }
        public void Delete(string id)
        {
            for (int i = 0; i < People.Count; i++)
            {
                if (People[i]["Id"].ToString() == id)
                {
                    Console.Clear();
                    Console.WriteLine("Pessoa " + People[i]["Nome"] + " deletada com sucesso!");
                    People.RemoveAt(i);
                    break;
                }
                else
                {
                    Console.WriteLine("Não há nenhuma pessoa com esse ID no sistema");
                }
            }
        }
    }
}