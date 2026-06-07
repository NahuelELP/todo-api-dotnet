# Projeto TODO — Web API em ASP.NET Core

## Descrição

Uma **API REST** para a gestão de tarefas (lista de afazeres / *TODO*), construída com
**ASP.NET Core** e **Entity Framework Core** sobre **SQL Server**.

A API permite criar, consultar, atualizar e eliminar tarefas (CRUD completo). Cada tarefa tem
um título, uma descrição opcional, um estado (concluída ou não) e uma data de criação atribuída
automaticamente. Os dados de entrada e de saída são tratados através de *DTOs* separados, e a
documentação interativa é disponibilizada via **Swagger UI**.

### Funcionalidades

- Listar todas as tarefas
- Consultar uma tarefa por identificador
- Criar uma nova tarefa
- Atualizar uma tarefa existente (incluindo marcá-la como concluída)
- Eliminar uma tarefa
- Validação automática dos dados de entrada (por exemplo, título obrigatório)
- Documentação interativa em **Swagger UI**

## Stack / Tecnologias

| Tecnologia | Versão | Função |
|---|---|---|
| .NET / ASP.NET Core | 9 | *Framework* da Web API |
| Entity Framework Core | 9.0.16 | ORM para acesso à base de dados |
| EF Core SQL Server | 9.0.16 | Fornecedor de base de dados |
| SQL Server | — | Base de dados relacional |
| Swashbuckle (Swagger) | 10.2.1 | Documentação OpenAPI / Swagger UI |

Estilo da API: **Controllers** (ASP.NET Core MVC).

## Estrutura do projeto

```
ProyectoTODO/
├── ProyectoTODO.sln                      # Ficheiro da solução
├── README.md
├── .gitignore
└── ProyectoTODO.Api/                     # Projeto Web API
    ├── Controllers/
    │   └── TareasController.cs           # Endpoints do CRUD de tarefas
    ├── Data/
    │   └── AppDbContext.cs               # DbContext (ligação e mapeamento EF Core)
    ├── Models/
    │   └── Tarea.cs                      # Entidade Tarefa (tabela na base de dados)
    ├── DTOs/
    │   ├── Request/                      # Objetos de entrada (pedido)
    │   │   ├── CrearTareaRequest.cs
    │   │   └── ActualizarTareaRequest.cs
    │   └── Response/                     # Objetos de saída (resposta)
    │       └── TareaResponse.cs
    ├── Migrations/                       # Migrações do EF Core (criação de tabelas)
    ├── Program.cs                        # Configuração da aplicação (DbContext + Swagger)
    └── appsettings.json                  # Configuração (cadeia de ligação)
```

### Descrição das pastas

- **Models/** — As entidades do domínio. `Tarea` representa a tabela `Tareas` na base de dados.
- **Data/** — O `AppDbContext`, que define os `DbSet` e o mapeamento das entidades para o SQL Server.
- **DTOs/** — Objetos de transferência de dados, separados em `Request/` (entrada) e `Response/` (saída),
  para não expor a entidade diretamente.
- **Controllers/** — Os controladores que expõem os *endpoints* HTTP do CRUD.
- **Migrations/** — As migrações geradas pelo EF Core, que descrevem a criação e a evolução das tabelas.

## Nota sobre o desenvolvimento

Esta API foi desenvolvida com ajudas simples do **Claude Code**. A direção, as decisões de
desenho e as instruções foram do autor; o Claude Code apoiou na escrita do código passo a passo.
