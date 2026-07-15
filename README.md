# TaskManager

Aplicação full-stack de gerenciamento de tarefas: criar, listar, filtrar por status, editar, concluir e excluir tarefas.

- **Backend**: .NET 8 / C#, Clean Architecture (Domain → Application → Infrastructure → Api), CQRS com MediatR, EF Core + SQLite.
- **Frontend**: Next.js 16 (App Router) / React 19 / TypeScript, consumindo a API REST do backend.

## Estrutura do repositório

```
TaskManager/
├── Backend/
│   ├── src/
│   │   ├── 1 - Host/TaskManager.Api/            # Controllers, DI, Program.cs (camada de apresentação)
│   │   ├── 2 - Application/TaskManager.Application/  # CQRS: commands, queries, handlers, validators, behaviors
│   │   ├── 3 - Infrastructure/TaskManager.Infrastructure/ # EF Core, repositório, migrations
│   │   └── 4 - Domain/TaskManager.Domain/       # Entidades, regras de negócio, Result pattern
│   ├── Dockerfile
│   └── TaskManager.sln
├── Frontend/task-manager-front/
│   ├── app/                 # Rotas Next.js (App Router) — só composição, sem lógica
│   ├── components/          # ui/ (primitivos) e tasks/ (feature) — apresentação pura
│   ├── hooks/                # useTasks: orquestração de estado, loading e erro
│   ├── lib/api/               # Cliente HTTP puro, só fala com a API .NET
│   ├── types/                  # Contratos compartilhados (Task, TaskStatus)
│   └── Dockerfile
└── docker-compose.yml
```

A separação de camadas do frontend espelha a do backend: `lib/api` (Infrastructure) → `hooks` (Application/casos de uso) → `components` (Host/apresentação).

## Rodando com Docker (recomendado)

Pré-requisito: [Docker Desktop](https://www.docker.com/products/docker-desktop/) instalado e em execução.

```bash
docker compose up --build
```

- Frontend: http://localhost:3000
- API: http://localhost:5108
- Swagger: http://localhost:5108/swagger (ambiente de desenvolvimento)

O backend aplica as migrations do EF Core automaticamente na inicialização e persiste o SQLite em um volume Docker nomeado (`api-data`), então os dados sobrevivem a reinícios do container.

Para derrubar:

```bash
docker compose down          # mantém os dados
docker compose down -v       # remove também o volume (apaga os dados)
```

## Rodando sem Docker

### Backend

Pré-requisito: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
cd Backend
dotnet run --project "src/1 - Host/TaskManager.Api"
```

A API sobe em `http://localhost:5108` (perfil `http` do `launchSettings.json`) e aplica as migrations automaticamente no startup, criando `taskmanager.db` (SQLite) na pasta do projeto.

> Se você rodar pelo Visual Studio com o perfil **https**, a API também escuta em `https://localhost:7040` — use a porta HTTP (5108) pro frontend, que é a que não exige confiar num certificado de desenvolvimento.

### Frontend

Pré-requisito: [Node.js 20+](https://nodejs.org/).

```bash
cd Frontend/task-manager-front
cp .env.example .env.local   # já vem com NEXT_PUBLIC_API_BASE_URL=http://localhost:5108
npm install
npm run dev
```

Acesse `http://localhost:3000`. O backend precisa estar rodando antes (a API base URL é lida do `.env.local`).

## Variáveis de ambiente

| Variável | Onde | Padrão | Descrição |
|---|---|---|---|
| `ConnectionStrings__DefaultConnection` | Backend | `Data Source=taskmanager.db` | Connection string do SQLite (formato .NET: `__` = seção aninhada) |
| `NEXT_PUBLIC_API_BASE_URL` | Frontend | `http://localhost:5108` | URL base da API que o navegador vai chamar |

## API REST

Todas as respostas de erro seguem o formato `ProblemDetails` (`title`, `detail`, `status`).

| Método | Rota | Descrição | Sucesso | Erros |
|---|---|---|---|---|
| `POST` | `/tasks` | Cria uma tarefa (`title`, `description`) | `201 Created` | `400` validação |
| `GET` | `/tasks?status={pending\|in_progress\|done}` | Lista tarefas, com filtro opcional por status | `200 OK` | `400` status inválido |
| `PUT` | `/tasks/{id}` | Atualiza título/descrição e status de uma tarefa | `200 OK` | `400` validação / `404` não encontrada |
| `DELETE` | `/tasks/{id}` | Exclui uma tarefa | `204 No Content` | `404` não encontrada |

### Modelo da tarefa

```json
{
  "id": "guid",
  "title": "string",
  "description": "string",
  "status": "pending | in_progress | done",
  "createdAt": "2026-07-15T12:00:00Z",
  "updatedAt": null
}
```

`id`, `createdAt` e `updatedAt` são **sempre gerados pelo backend** — nunca aceitos como entrada do cliente. `createdAt` é definido na criação da entidade (`TaskItem.Create`) e `updatedAt` é atualizado pelo domínio a cada alteração (`Update`/`ChangeStatus`), nunca pela camada de apresentação.

Regras de negócio relevantes:
- Tarefas com status `done` não podem ser editadas (título/descrição) nem mudar de status pela API — refletido também na UI, que oculta os botões "Editar"/"Concluir" nesse caso.

## Arquitetura do backend (CQRS)

Cada operação é um `Command` ou `Query` do MediatR, passando por um pipeline de behaviors antes do handler:

```
LoggingBehavior → UnhandledExceptionBehavior → ValidationBehavior → Handler
```

- **ValidationBehavior**: roda os validators do FluentValidation e curto-circuita com `Result.Failure` antes de chegar no handler, se inválido.
- **LoggingBehavior**: loga duração e resultado (sucesso/falha) de cada requisição.
- **UnhandledExceptionBehavior**: loga exceções não tratadas antes de repassá-las ao `GlobalExceptionHandler` da Api, que responde `500` com `ProblemDetails`.

Erros de domínio (ex: tarefa não encontrada, tarefa concluída não pode ser editada) usam o `Result`/`Result<T>` pattern em vez de exceções, mapeados para `400`/`404` na camada Api.

## Stack

**Backend**: .NET 8, ASP.NET Core, EF Core 9 (SQLite), MediatR, FluentValidation, Swashbuckle (Swagger).

**Frontend**: Next.js 16, React 19, TypeScript, Tailwind CSS v4, lucide-react.
