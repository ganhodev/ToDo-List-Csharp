using System.ComponentModel.DataAnnotations;

namespace TodoList.Models;

public class Tarefa
{
    [Key]
    public int IdTarefa { get; set; }
    public string TituloTarefa { get; set; } = string.Empty;
    public bool EstadoTarefa { get; set; } = false;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}