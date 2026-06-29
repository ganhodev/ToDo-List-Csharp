# 📝 TodoList v2.0 — Web API com SQLite

Evolução do projeto TodoList, agora como uma **API REST** desenvolvida com ASP.NET Core, Entity Framework Core e SQLite.

> 👉 Versão anterior (console app): branch `main`

## 💡 Sobre o projeto

API REST para gerenciamento de tarefas com persistência em banco de dados SQLite. Documentação interativa disponível via Swagger.

## ⚙️ Funcionalidades

- ✅ Criar tarefa
- 📋 Listar todas as tarefas
- 🔍 Buscar tarefa por ID
- ✔️ Marcar tarefa como concluída
- 🗑️ Remover tarefa por ID

## 🛠️ Tecnologias utilizadas

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQLite
- Swagger (Swashbuckle)

## 🏗️ Estrutura do projeto
TodoList/
├── Controllers/
│   └── TarefaController.cs   # Endpoints HTTP
├── Data/
│   └── AppDbContext.cs        # Contexto do EF Core
├── DTOs/
│   └── TarefaDto.cs           # Objetos de entrada/saída
├── Models/
│   └── Tarefa.cs              # Modelo da entidade
├── Services/
│   └── TarefaService.cs       # Lógica de negócio
└── Program.cs                 # Configuração da aplicação

## 🔗 Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/tarefa` | Lista todas as tarefas |
| GET | `/api/tarefa/{id}` | Busca tarefa por ID |
| POST | `/api/tarefa` | Cria nova tarefa |
| PATCH | `/api/tarefa/{id}/completar` | Marca como concluída |
| DELETE | `/api/tarefa/{id}` | Remove tarefa |

## 📸 Swagger

![Swagger](imagens/swagger.png)

## ▶️ Como rodar

**Pré-requisitos:** .NET 10 SDK instalado.

```bash
git clone https://github.com/ganhodev/ToDo-List-Csharp.git
cd ToDo-List-Csharp
git checkout v2-api-sqlite
dotnet run
```

Acesse a documentação em: `http://localhost:{porta}/swagger`

## 📚 O que aprendi neste projeto

- ASP.NET Core Web API com controllers e rotas HTTP
- Entity Framework Core com SQLite e migrations
- Injeção de dependência com lifetimes (Scoped)
- DTOs para separar modelo interno da API
- Padrão async/await em operações de banco de dados
- Documentação de API com Swagger

## 🔜 Próximas versões

| Versão | Descrição |
|--------|-----------|
| v3.0 | Frontend com HTML/CSS/JS consumindo a API |

## 👨‍💻 Autor

Desenvolvido como parte da jornada de aprendizado em .NET — rumo ao projeto Zona Vermelha.