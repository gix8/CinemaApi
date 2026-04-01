# CinemaApi

Sistema CRUD completo para um Cinema desenvolvido com ASP.NET Core 8, Entity Framework Core e MySQL.

## Integrantes da equipe
- Leonardo Miguel Dubena Munhoz Alvez
- Bernardo Fofano
- Giovani Xiscatti Arndt
- João Vitor Oliveira dos Santos

---

## Estrutura do Projeto

```
CinemaApi/
├── Controllers/
│   ├── FilmesController.cs
│   ├── SalasController.cs
│   └── SessoesController.cs
├── Data/
│   └── AppDbContext.cs
├── Models/
│   ├── Filme.cs
│   ├── Sala.cs
│   └── Sessao.cs
├── Migrations/          ← gerado automaticamente
├── Properties/
│   └── launchSettings.json
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
├── CinemaApi.csproj
├── .gitignore
└── commit
```

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- MySQL rodando (porta padrão **3307** — ajuste no `appsettings.json` se necessário)
- [dotnet-ef](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) instalado globalmente

---

## Configuração

### 1. Ajustar a connection string

Abra `appsettings.json` e edite a senha e a porta conforme seu ambiente:

```json
"ConnPadrao": "Server=localhost;Port=3307;Database=trabalho;User=root;Password=SUA_SENHA"
```

> O banco de dados se chama **trabalho** conforme exigido.

---

## Comandos para rodar o projeto

### Instalar a ferramenta dotnet-ef (caso não tenha)
```bash
dotnet tool install --global dotnet-ef
```

### Restaurar dependências
```bash
dotnet restore
```

### Criar a Migration inicial
```bash
dotnet ef migrations add Inicial
```

### Aplicar a Migration (cria o banco e as tabelas)
```bash
dotnet ef database update
```

### Executar o projeto
```bash
dotnet run
```

### Acessar o Swagger
Abra no navegador:
```
http://localhost:5211/swagger
```

---

## Endpoints disponíveis

### Filmes — `api/filmes`
| Método | Rota              | Descrição              |
|--------|-------------------|------------------------|
| GET    | api/filmes        | Lista todos os filmes  |
| GET    | api/filmes/{id}   | Busca filme por ID     |
| POST   | api/filmes        | Cria um novo filme     |
| PUT    | api/filmes/{id}   | Atualiza um filme      |
| DELETE | api/filmes/{id}   | Remove um filme        |

### Salas — `api/salas`
| Método | Rota             | Descrição             |
|--------|------------------|-----------------------|
| GET    | api/salas        | Lista todas as salas  |
| GET    | api/salas/{id}   | Busca sala por ID     |
| POST   | api/salas        | Cria uma nova sala    |
| PUT    | api/salas/{id}   | Atualiza uma sala     |
| DELETE | api/salas/{id}   | Remove uma sala       |

### Sessões — `api/sessoes`
| Método | Rota               | Descrição               |
|--------|--------------------|-------------------------|
| GET    | api/sessoes        | Lista todas as sessões  |
| GET    | api/sessoes/{id}   | Busca sessão por ID     |
| POST   | api/sessoes        | Cria uma nova sessão    |
| PUT    | api/sessoes/{id}   | Atualiza uma sessão     |
| DELETE | api/sessoes/{id}   | Remove uma sessão       |

---

## Exemplos de JSON para testes

### POST api/filmes
```json
{
  "titulo": "Inception",
  "genero": "Ficção Científica",
  "duracaoMinutos": 148,
  "classificacaoIndicativa": 14
}
```

### POST api/salas
```json
{
  "nome": "Sala 1",
  "capacidade": 150,
  "tipo": "3D"
}
```

### POST api/sessoes
```json
{
  "filmeId": 1,
  "salaId": 1,
  "dataHora": "2026-04-10T19:30:00",
  "preco": 35.00
}
```

---

## Versionamento com Git

```bash
git init
git add .
git commit -m "Projeto inicial - Cinema API"
git push
```
