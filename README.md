# TaskManager API

Este projeto foi desenvolvido como parte do desafio prático do curso de C# da RocketSeat, nível 4: "Arquitetura em camadas no .NET".

## Desenvolvedor
Willian Carlos Gomes

## Sobre o Projeto
Esta API REST foi desenvolvida em .NET 8 para gerenciar tarefas de um sistema de produtividade. O projeto implementa operações CRUD completas (Create, Read, Update, Delete) com validações robustas, documentação via Swagger e uma arquitetura bem estruturada utilizando Clean Architecture com separação de responsabilidades em camadas.

## Funcionalidades
✅ Criação de tarefas
✅ Listagem de todas as tarefas
✅ Busca de tarefa por ID
✅ Atualização de tarefas
✅ Exclusão de tarefas
✅ Validações completas
✅ Documentação Swagger
✅ Tratamento de erros
✅ Arquitetura em camadas
✅ CORS configurado

## Tecnologias Utilizadas
- .NET 8
- ASP.NET Core Web API
- Swagger/OpenAPI
- Clean Architecture
- Dependency Injection
- Logging

## Estrutura do Projeto
```
TaskManager/
├── TaskManager.API/                 # Camada de Apresentação
│   ├── Controllers/
│   │   └── TaskController.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── Program.cs
│   └── appsettings.json
├── TaskManager.Application/         # Camada de Aplicação
│   └── UseCases/Tasks/
│       ├── Register/
│       ├── GetAll/
│       ├── GetById/
│       ├── Update/
│       └── Delete/
└── TaskManager.Communication/       # Camada de Comunicação
    ├── Enums/
    │   ├── TaskPriority.cs
    │   └── TaskStatus.cs
    ├── Requests/
    │   └── RequestTaskJson.cs
    └── Responses/
        ├── ResponseTaskJson.cs
        ├── ResponseAllTasksJson.cs
        ├── ResponseShortTaskJson.cs
        ├── ResponseRegisteredTaskJson.cs
        └── ResponseErrorsJson.cs
```

## Como Executar
1. Clone o repositório
2. Navegue até a pasta do projeto
3. Execute os comandos:
   ```bash
   dotnet restore
   dotnet build
   dotnet run
   ```
4. Acesse a documentação Swagger em: https://localhost:7094 (ou a porta configurada)

## Endpoints da API
- `GET /api/task` - Lista todas as tarefas
- `GET /api/task/{id}` - Busca tarefa por ID
- `POST /api/task` - Cria uma nova tarefa
- `PUT /api/task/{id}` - Atualiza uma tarefa
- `DELETE /api/task/{id}` - Exclui uma tarefa

## Modelo de Dados
Cada tarefa possui:

- **ID único**: Identificador único da tarefa
- **Nome**: Título da tarefa
- **Descrição**: Detalhes sobre a tarefa
- **Prioridade**: Baixa, Média ou Alta (enum)
- **Data Limite**: Data limite para conclusão
- **Status**: Aguardando, Em Andamento ou Concluída (enum)

## Status Codes
A API retorna os seguintes status codes:

- **200**: Sucesso
- **201**: Criado com sucesso
- **204**: No Content (atualização/exclusão)
- **400**: Dados inválidos
- **404**: Não encontrado
- **500**: Erro interno do servidor

## Arquitetura
O projeto segue os princípios da Clean Architecture com três camadas principais:

1. **Camada de Comunicação**: DTOs, Enums e contratos de comunicação
2. **Camada de Aplicação**: Casos de uso e regras de negócio
3. **Camada de API**: Controllers e configurações da aplicação

Esta separação garante baixo acoplamento, alta coesão e facilita a manutenção e evolução do código.
# dotnet-taskManager
