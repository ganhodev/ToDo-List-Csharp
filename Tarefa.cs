
namespace TodoList;

public class Tarefa
{
    public int IdTarefa { get; set; }

    public string TituloTarefa { get; set; }

    public bool EstadoTarefa { get; set; }

    private static int _contador = 0;


    internal Tarefa(string tituloTarefa)
    {
        TituloTarefa = tituloTarefa;
        EstadoTarefa = false;
        IdTarefa = _contador++;
    }
}
