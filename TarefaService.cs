using System.Security.Cryptography.X509Certificates;

namespace TodoList;

internal class TarefaService
{
    private List<Tarefa> listaTarefas = new List<Tarefa>();

    public void AdicionarTarefa(string titulo)
    {
        var novaTarefa = new Tarefa(titulo);
        listaTarefas.Add(novaTarefa);
    }

    public void ListarTarefas()
    {
        foreach(var tarefas in listaTarefas)
        {
            string estado;

            if (tarefas.EstadoTarefa)
            {
                estado = "Concluído!";
            }else
            {
                estado = "Pendente";
            }
            Console.WriteLine($"Id da tarefa - {tarefas.IdTarefa} - " +
                $"Titulo da tarefa: {tarefas.TituloTarefa} - "  +
                $" Estado da tarefa: {estado}");
        } 
    }

    public void CompletarTarefa(int id)
    {
        foreach(var tarefas in listaTarefas)
        {
            if (tarefas.IdTarefa.Equals(id)) {
                tarefas.EstadoTarefa = true;
                break;
            }
        }
    }

    public void RemoverTarefa(int id)
    {
        foreach(var tarefas in listaTarefas)
        {
            if(tarefas.IdTarefa.Equals(id))
            {
                listaTarefas.Remove(tarefas);
                break;
            }
        }
    }
}
