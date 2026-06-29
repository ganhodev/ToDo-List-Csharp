using Microsoft.AspNetCore.Mvc;
using TodoList.DTOs;
using TodoList.Services;

namespace TodoList.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TarefaController : ControllerBase
{
    private readonly TarefaService _service;

    public TarefaController(TarefaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var tarefas = await _service.ListarTarefasAsync();
        return Ok(tarefas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPorId(int id)
    {
        var tarefa = await _service.BuscarPorIdAsync(id);
        return tarefa is null ? NotFound() : Ok(tarefa);
    }

    [HttpPost]
    public async Task<IActionResult> Adicionar([FromBody] CriarTarefaDto dto)
    {
        var tarefa = await _service.AdicionarTarefaAsync(dto);
        return CreatedAtAction(nameof(BuscarPorId), new { id = tarefa.IdTarefa }, tarefa);
    }
    
    [HttpPatch("{id}/completar")]
    public async Task<IActionResult> Completar(int id)
    {
        var sucesso = await _service.CompletarTarefaAsync(id);
        return sucesso ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remover(int id)
    {
        var sucesso = await _service.RemoverTarefaAsync(id);
        return sucesso ? NoContent() : NotFound();
    }
}