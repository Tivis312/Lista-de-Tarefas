using System;
using System.Collections.Generic;

class Program
{
    static List<Tarefa> tarefas = new List<Tarefa>();

    static void Main()
    {
        int opcao;

        do
        {
            Console.Clear();
            MostrarMenu();
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    AdicionarTarefa();
                    break;
                case 2:
                    ListarTarefas();
                    break;
                case 3:
                    ConcluirTarefa();
                    break;
                case 4:
                    RemoverTarefa();
                    break;
                case 0:
                    Console.WriteLine("Encerrando o programa...");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();

        } while (opcao != 0);
    }

    static void MostrarMenu()
    {
        Console.WriteLine("=== LISTA DE TAREFAS ===\n");
        Console.WriteLine("1 - Adicionar tarefa");
        Console.WriteLine("2 - Listar tarefas");
        Console.WriteLine("3 - Concluir tarefa");
        Console.WriteLine("4 - Remover tarefa");
        Console.WriteLine("0 - Sair");
        Console.Write("\nEscolha uma opção: ");
    }

    static void AdicionarTarefa()
    {
        Console.Write("Digite a descrição da tarefa: ");
        string descricao = Console.ReadLine();

        tarefas.Add(new Tarefa(descricao));
        Console.WriteLine("Tarefa adicionada com sucesso.");
    }

    static void ListarTarefas()
    {
        Console.WriteLine("\nTAREFAS:");

        if (tarefas.Count == 0)
        {
            Console.WriteLine("Nenhuma tarefa cadastrada.");
            return;
        }

        for (int i = 0; i < tarefas.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {tarefas[i]}");
        }
    }

    static void ConcluirTarefa()
    {
        ListarTarefas();
        Console.Write("\nDigite o número da tarefa para concluir: ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index >= 0 && index < tarefas.Count)
        {
            tarefas[index].Concluida = true;
            Console.WriteLine("Tarefa marcada como concluída.");
        }
        else
        {
            Console.WriteLine("Tarefa inválida.");
        }
    }

    static void RemoverTarefa()
    {
        ListarTarefas();
        Console.Write("\nDigite o número da tarefa para remover: ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index >= 0 && index < tarefas.Count)
        {
            tarefas.RemoveAt(index);
            Console.WriteLine("Tarefa removida.");
        }
        else
        {
            Console.WriteLine("Tarefa inválida.");
        }
    }
}
