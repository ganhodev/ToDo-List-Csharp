# 📝 TodoList v3.0 — Frontend + API

Evolução do projeto TodoList, agora com uma **interface web completa** consumindo a API REST construída na v2.

> 👉 Versão anterior (API sem frontend): branch `v2-api-sqlite`
> 👉 Versão original (console app): branch `main`

## 💡 Sobre o projeto

Aplicação full stack simples para gerenciamento de tarefas. O frontend (HTML, CSS e JavaScript puro) é servido pela própria API ASP.NET Core e consome os endpoints via `fetch`.

## ⚙️ Funcionalidades

- ✅ Criar tarefa
- 📋 Listar todas as tarefas
- ✔️ Marcar tarefa como concluída
- 🗑️ Remover tarefa

## 🛠️ Tecnologias utilizadas

**Backend**
- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQLite
- Swagger (Swashbuckle)

**Frontend**
- HTML5
- CSS3
- JavaScript (Fetch API)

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
├── wwwroot/
│   ├── index.html              # Página principal
│   ├── css/
│   │   └── style.css           # Estilos da aplicação
│   └── js/
│       └── app.js              # Lógica de consumo da API
└── Program.cs                  # Configuração da aplicação

## 🔗 Endpoints da API

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/tarefa` | Lista todas as tarefas |
| GET | `/api/tarefa/{id}` | Busca tarefa por ID |
| POST | `/api/tarefa` | Cria nova tarefa |
| PATCH | `/api/tarefa/{id}/completar` | Marca como concluída |
| DELETE | `/api/tarefa/{id}` | Remove tarefa |

## 📸 Demonstração

**Frontend**
![Frontend](imagens/frontend.png)

**Swagger**
![Swagger](imagens/swagger.png)

## ▶️ Como rodar

**Pré-requisitos:** .NET 10 SDK instalado.

```bash
git clone https://github.com/ganhodev/ToDo-List-Csharp.git
cd ToDo-List-Csharp
git checkout v3-frontend
dotnet run
```

Acesse a aplicação em: `http://localhost:55044/index.html`
Acesse a documentação da API em: `http://localhost:55044/swagger`

## 📚 O que aprendi neste projeto

- Servir arquivos estáticos (HTML, CSS, JS) via `wwwroot` no ASP.NET Core
- Consumo de API REST com JavaScript (`fetch`, `async/await`)
- Manipulação dinâmica do DOM
- Integração completa entre frontend e backend
- Fluxo de requisições HTTP (GET, POST, PATCH, DELETE) do lado do cliente

## 🔜 Próximos passos

| Ideia | Descrição |
|-------|-----------|
| Validações | Adicionar mensagens de erro mais claras no frontend |
| Autenticação | Implementar login de usuário |
| Deploy | Publicar a aplicação em um serviço de hospedagem gratuito |

## 👨‍💻 Autor

Desenvolvido como parte da jornada de aprendizado em .NET e construção do projeto Zona Vermelha.