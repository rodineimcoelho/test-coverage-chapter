# Todo API com Cobertura de Testes

Este projeto é uma API REST desenvolvida em ASP.NET Core que gerencia itens de Todo (tarefas), demonstrando boas práticas de desenvolvimento com testes unitários e análise de cobertura de código.

## Tecnologias Utilizadas

- ASP.NET Core
- Entity Framework Core
- xUnit para testes unitários
- ReportGenerator para relatórios de cobertura de código

## Estrutura do Projeto

- `TodoApi/` - Projeto principal da API
  - `Controllers/` - Controladores da API
  - `Models/` - Classes de modelo e contexto do banco de dados
  - `Repositories/` - Implementação do padrão repositório
- `TodoApi.Tests/` - Projeto de testes unitários
- `coveragereport/` - Relatórios de cobertura de código gerados

## Como Executar

1. Clone o repositório
2. Navegue até a pasta do projeto
3. Execute os comandos:

```powershell
dotnet restore
dotnet build
dotnet run --project TodoApi
```

## Executando os Testes

Para executar os testes e gerar o relatório de cobertura:

```powershell
dotnet test --collect:"XPlat Code Coverage"
reportgenerator -reports:"TodoApi.Tests\TestResults\[guid]\coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:Html
```

O relatório de cobertura estará disponível na pasta `coveragereport/index.html`

## Endpoints da API

- GET `/api/TodoItems` - Lista todos os itens
- GET `/api/TodoItems/{id}` - Obtém um item específico
- POST `/api/TodoItems` - Cria um novo item
- PUT `/api/TodoItems/{id}` - Atualiza um item existente
- DELETE `/api/TodoItems/{id}` - Remove um item

## Estrutura do Código

- `TodoItem` - Modelo que representa um item de tarefa
- `TodoContext` - Contexto do Entity Framework para acesso ao banco de dados
- `TodoItemRepository` - Implementação do padrão repositório para operações com items
- `TodoItemsController` - Controller que expõe os endpoints da API
- `TodoItemsControllerTests` - Testes unitários do controller
