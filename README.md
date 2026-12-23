# Sistema de Aulas On-line (Isolamento de Alunos)

Plataforma web de aulas on-line em tempo real onde o **professor** visualiza, ouve e controla todos os alunos da sala, enquanto cada **aluno** se comunica exclusivamente com o professor — **sem ver, ouvir ou saber da existência de outros alunos**.

---

## Principais Funcionalidades

* **Isolamento Assimétrico de Alunos:**
  * **Professor:** Publica áudio/vídeo e recebe (*subscribe*) o áudio/vídeo de todos os alunos da sala.
  * **Aluno:** Publica áudio/vídeo e recebe apenas o áudio/vídeo do professor.
* **Controle Remoto de Mídia:** O professor pode habilitar ou desabilitar individualmente o microfone e a câmera de cada aluno em tempo real.
* **Chat Privado Professor ↔ Aluno:** Cada aluno possui um canal de mensagens exclusivo com o professor, sem vazamento de informações para outros participantes.
* **Gestão de Turmas e Aulas:** Agendamento, controle de presença e histórico de estado de mídia dos participantes.

---

## Stack Tecnológica

* **Backend:** ASP.NET Core Web API (.NET 10 LTS) + SignalR
* **Frontend:** Angular (Standalone Components)
* **Motor de Vídeo (WebRTC / SFU):** LiveKit
* **Banco de Dados:** PostgreSQL (com Entity Framework Core 10 + Npgsql)

---

## Arquitetura do Sistema

### Estrutura do Backend (`AulaOnline.Backend/`)

Organizada em camadas (Clean Architecture simplificada) utilizando o formato moderno de solução `.slnx`:

```text
AulaOnline.Backend/
├── src/
│   ├── AulaOnline.Domain/             # Entidades e enums de negócio (sem dependências externas)
│   │   ├── Entities/                  # Usuario, Turma, Aula, AulaParticipante, MensagemPrivada
│   │   └── Enums/                     # UserRole, AulaStatus
│   │
│   ├── AulaOnline.Application/        # Casos de uso, DTOs e interfaces
│   │   ├── DTOs/                      # Records de Request/Response
│   │   ├── Interfaces/                # ILiveKitService, ITokenService, IRepositories
│   │   └── Services/                  # AulaService, AuthService, ChatService
│   │
│   ├── AulaOnline.Infrastructure/     # Persistência e integrações externas
│   │   ├── Data/                      # AppDbContext (EF Core 10 + Npgsql)
│   │   ├── Migrations/                # Migrations do PostgreSQL
│   │   └── Services/                  # LiveKitService (geração de JWT e controle de salas)
│   │
│   └── AulaOnline.Api/                # API HTTP e WebSockets
│       ├── Controllers/               # AuthController, AulasController, TurmasController
│       ├── Hubs/                      # AulaHub (SignalR: comandos de mic/cam e chat privado)
│       ├── Program.cs                 # DI, JWT, SignalR, CORS e OpenAPI nativo
│       └── appsettings.json           # ConnectionString do PostgreSQL e chaves do LiveKit
├── Directory.Build.props              # Configuração centralizada do TargetFramework (net10.0)
└── AulaOnline.slnx                    # Solução moderna do .NET
```

### Estrutura do Frontend (`aula-online-frontend/`)

```text
aula-online-frontend/
└── src/app/
    ├── core/                          # Serviços singleton, guards e interceptors
    │   ├── guards/                    # auth.guard.ts, role.guard.ts
    │   ├── interceptors/              # auth.interceptor.ts
    │   └── services/
    │       ├── auth.service.ts        # Login e leitura do perfil (Professor/Aluno)
    │       ├── livekit.service.ts     # Conexão WebRTC com o LiveKit (livekit-client)
    │       └── signalr.service.ts     # Conexão com AulaHub (comandos e chat)
    │
    ├── features/
    │   ├── auth/                      # Tela de login
    │   ├── dashboard/                 # Lista de turmas e aulas
    │   └── sala-aula/
    │       ├── professor-view/        # Grade de alunos + controles de mic/cam + chat por aluno
    │       ├── aluno-view/            # Vídeo do professor + próprio preview + chat privado
    │       └── shared-components/     # Controles de mídia e chat reutilizáveis
    │
    └── shared/
        └── models/                    # Interfaces TypeScript espelhando os DTOs do .NET
```

---

## Como Funciona o Isolamento e o Controle

1. **Entrada na Aula (`POST /api/aulas/{id}/entrar`):** O backend valida a matrícula do usuário na turma e gera um token JWT do **LiveKit** com permissões assimétricas:
   * **Professor:** Permissão para publicar e assinar (*subscribe*) todos os participantes da sala.
   * **Aluno:** Permissão para publicar e nenhuma permissão para listar ou assinar outros alunos.
2. **Controle de Microfone e Câmera:** Quando o professor altera o estado de mídia de um aluno via **SignalR (`AulaHub`)**, o backend atualiza o estado no PostgreSQL, solicita ao **LiveKit** o bloqueio/desbloqueio da *track* no servidor e notifica exclusivamente a conexão SignalR daquele aluno.
3. **Chat Privado:** Cada aluno é alocado em um grupo exclusivo no SignalR (`aula_{aulaId}_aluno_{alunoId}`). O professor tem acesso a todos os grupos da aula, garantindo privacidade total entre os participantes.

---

## Pré-requisitos

* [.NET 10 SDK](https://dotnet.microsoft.com/)
* [Node.js](https://nodejs.org/) (LTS) e Angular CLI
* [PostgreSQL](https://www.postgresql.org/)
* Servidor [LiveKit](https://livekit.io/) (local via Docker ou LiveKit Cloud)

---

## Como Executar Localmente

### 1. Clonar o repositório

```bash
git clone https://github.com/seu-usuario/seu-repositorio.git
cd seu-repositorio
```

### 2. Configurar o Backend (.NET 10)

Configure a string de conexão do PostgreSQL e as credenciais do LiveKit em `AulaOnline.Backend/src/AulaOnline.Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=aula_online;Username=postgres;Password=sua_senha"
  },
  "LiveKit": {
    "Url": "ws://localhost:7880",
    "ApiKey": "SUA_API_KEY",
    "ApiSecret": "SEU_API_SECRET"
  }
}
```

Aplique as migrations e inicie a API:

```bash
cd AulaOnline.Backend
dotnet ef database update --project src/AulaOnline.Infrastructure --startup-project src/AulaOnline.Api
dotnet run --project src/AulaOnline.Api
```

### 3. Configurar o Frontend (Angular)

```bash
cd aula-online-frontend
npm install
npm start
```

---

## Licença

Este projeto está sob a licença [MIT](LICENSE).