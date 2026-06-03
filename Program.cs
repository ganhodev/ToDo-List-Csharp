using TodoList;

TarefaService tarefaService = new TarefaService();

string opcao;

do
{
    Console.Clear(); 
    Console.WriteLine("=== MENU DE OPÇÕES ===");
    Console.WriteLine("1 - Adicionar tarefa(s)");
    Console.WriteLine("2 - Listar tarefa(s)");
    Console.WriteLine("3 - Completar tarefa(s)");
    Console.WriteLine("4 - Remover tarefa(s)");
    Console.WriteLine("5 - Sair");
    Console.Write("Escolha uma opção: ");

    opcao = Console.ReadLine();

    switch(opcao)
    {
        case "1":
            Console.WriteLine("\nVocê escolheu adicionar tarefa(s)");
            string? adicionarTarefas;
            Console.WriteLine("Qual nome para essa tarefa?");
            adicionarTarefas = Console.ReadLine();
            tarefaService.AdicionarTarefa(adicionarTarefas ?? "Sem título");
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
            break;
        case "2":
            Console.WriteLine("\nVocê escolheu listar tarefa(s)");
            tarefaService.ListarTarefas();
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
            break;
        case "3":
            Console.WriteLine("\nVocê escolheu completar tarefa(s)");
            int idDaTarefaCompletar;
            Console.WriteLine("Qual o id da tarefa que deseja completar?");
            idDaTarefaCompletar = int.Parse(Console.ReadLine());
            tarefaService.CompletarTarefa(idDaTarefaCompletar);
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
            break;
        case "4":
            Console.WriteLine("\nVocê escolheu remover tarefa(s)");
            int idDaTarefaRemover;
            Console.WriteLine("Qual tarefa você deseja remover?");
            idDaTarefaRemover = int.Parse(Console.ReadLine());
            tarefaService.RemoverTarefa(idDaTarefaRemover);
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
            break;
        case "5":
            Console.WriteLine("\nVocê escolheu sair do programa, Pressione qualquer tecla para sair.");
            Console.ReadKey();
            break;
        default:
            Console.WriteLine("\nOpção inválida! Pressione qualquer tecla para tentar novamente.");
            Console.ReadKey();
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            break;
    }
} while (opcao != "5");
