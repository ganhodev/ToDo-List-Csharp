📝 TodoList — Gerenciador de Tarefas em C#
Aplicação de console desenvolvida em C# como projeto de aprendizado, cobrindo os fundamentos de orientação a objetos e manipulação de coleções em .NET.

💡 Sobre o projeto
O TodoList é um gerenciador de tarefas que roda no terminal. O usuário pode adicionar, listar, completar e remover tarefas através de um menu interativo.
Este projeto foi desenvolvido como base de aprendizado antes de evoluir para uma versão com banco de dados e API REST — etapas planejadas nas próximas versões.

⚙️ Funcionalidades

✅ Adicionar tarefa
📋 Listar todas as tarefas com ID e estado
✔️ Marcar tarefa como concluída
🗑️ Remover tarefa por ID


🛠️ Tecnologias utilizadas

C#
.NET 10
Console Application


🏗️ Estrutura do projeto
TodoList/
├── Tarefa.cs          # Modelo da tarefa com ID automático
├── TarefaService.cs   # Lógica de negócio (CRUD em memória)
└── Program.cs         # Menu interativo no terminal

▶️ Como rodar
Pré-requisitos: .NET 10 SDK instalado.
bash# Clone o repositório
git clone https://github.com/ganhodev/todo-list-csharp.git

# Entre na pasta
cd todo-list-csharp

# Rode o projeto
dotnet run

📚 O que aprendi neste projeto

Modelagem de classes com propriedades e construtores
Variáveis estáticas para geração automática de ID
Manipulação de List<T> com os métodos Add, Remove e foreach
Separação de responsabilidades entre modelo, serviço e entrada do usuário
Estruturas de controle: switch, do/while, if/else


🔜 Próximas versões
VersãoDescriçãov2.0Persistência com banco de dados usando Entity Framework Corev3.0API REST com ASP.NET Core e Swagger

👨‍💻 Autor
Desenvolvido como parte da jornada de aprendizado em .NET — rumo ao projeto Zona Vermelha.