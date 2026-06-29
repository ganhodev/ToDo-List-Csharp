using Microsoft.EntityFrameworkCore;
using TodoList.Data;
using TodoList.DTOs;
using TodoList.Models;

namespace TodoList.Services;

public class TarefaService
{
    private readonly AppDbContext _context;

    public TarefaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TarefaResponseDto>> ListarTarefasAsync()
    {
        return await _context.Tarefas
            .Select(t => new TarefaResponseDto(t.IdTarefa, t.TituloTarefa, t.EstadoTarefa, t.CriadoEm))
            .ToListAsync();
    }

    public async Task<TarefaResponseDto?> BuscarPorIdAsync(int id)
    {
        var tarefa = await _context.Tarefas.FindAsync(id);
        if (tarefa is null) return null;
        return new TarefaResponseDto(tarefa.IdTarefa, tarefa.TituloTarefa, tarefa.EstadoTarefa, tarefa.CriadoEm);
    }

    public async Task<TarefaResponseDto> AdicionarTarefaAsync(CriarTarefaDto dto)
    {
        var tarefa = new Tarefa { TituloTarefa = dto.TituloTarefa };
        _context.Tarefas.Add(tarefa);
        await _context.SaveChangesAsync();
        return new TarefaResponseDto(tarefa.IdTarefa, tarefa.TituloTarefa, tarefa.EstadoTarefa, tarefa.CriadoEm);
    }

    public async Task<bool> CompletarTarefaAsync(int id)
    {
        var tarefa = await _context.Tarefas.FindAsync(id);
        if (tarefa is null) return false;

        tarefa.EstadoTarefa = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoverTarefaAsync(int id)
    {
        var tarefa = await _context.Tarefas.FindAsync(id);
        if (tarefa is null) return false;

        _context.Tarefas.Remove(tarefa);
        await _context.SaveChangesAsync();
        return true;
    }
}
