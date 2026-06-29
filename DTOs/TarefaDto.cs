namespace TodoList.DTOs;

public record CriarTarefaDto(string TituloTarefa);

public record TarefaResponseDto(
    int IdTarefa,
    string TituloTarefa,
    bool EstadoTarefa,
    DateTime CriadoEm
);