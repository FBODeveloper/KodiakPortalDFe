# Kodiak Portal DFe

API para armazenamento e distribuição de Documentos Fiscais Eletrônicos (NFe) e Boletos de empresas que utilizam o KodiakERP para seus clientes.

## Stack

- **Backend:** .NET 10, Dapper, Npgsql
- **Banco:** PostgreSQL 18
- **Auth:** API Key por empresa
- **Storage:** Local (GZip) → futuro S3
- **Docs:** NSwag (OpenAPI 3.0)

## Estrutura

```
src/
├── Kodiak.PortalDFe.API/           # Controllers, Middleware, Program.cs
├── Kodiak.PortalDFe.Core/          # Entities, DTOs, Interfaces
├── Kodiak.PortalDFe.Infra/         # Repositórios, Services, Storage
├── Kodiak.PortalDFe.UseCases/      # Lógica de negócio
└── Kodiak.PortalDFe.Client/        # Clientes gerados (TypeScript/C#)
    ├── TypeScript/
    └── CSharp/
```

## Banco de Dados

**Tabelas:**

| Tabela | Descrição |
|---|---|
| `empresa_kodiak` | Empresas cadastradas (CNPJ, razão social, chave_acesso) |
| `dfe_parceiro` | DFe recebidos (XML, hash, metadados) |

**Convenções:**
- snake_case para tabelas e colunas
- PKs: `id` UUID
- FKs: `id_tabela`

## Autenticação

| Rotas | Auth | Descrição |
|---|---|---|
| `EmpresaKodiak` | Não | Cadastro e gestão de empresas |
| `DfeParceiro` | Sim | Envio e consulta de XMLs |

**Uso:** Header `X-Api-Key` com o valor do campo `chave_acesso` da empresa ativa.

## Endpoints

### EmpresaKodiak (AllowAnonymous)

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/api/EmpresaKodiak` | Cadastrar empresa |
| `GET` | `/api/EmpresaKodiak` | Listar todas |
| `GET` | `/api/EmpresaKodiak/{id}` | Buscar por ID |
| `PUT` | `/api/EmpresaKodiak/{id}` | Atualizar |
| `PATCH` | `/api/EmpresaKodiak/{id}/toggle` | Ativar/Inativar |

### DfeParceiro (Authorize)

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/api/DfeParceiro` | Enviar XML (salva no DB + storage .gz) |
| `GET` | `/api/DfeParceiro/{id}` | Recuperar XML descompactado |

### Outros

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/health` | Health check |

## Storage

- **Implementação:** `LocalFileStorageService` com compactação GZip
- **Estrutura:** `{BasePath}/{cnpj_empresa}/{chave_dfe}.xml.gz`
- **Futuro:** migração para S3

## Documentação (NSwag)

A API usa NSwag para documentação OpenAPI 3.0.

**UIs disponíveis quando a API está rodando:**

| UI | URL | Descrição |
|---|---|---|
| Swagger UI | `/swagger` | UI interativa com "Try it out" |
| ReDoc | `/redoc` | Documentação alternativa mais detalhada |
| OpenAPI JSON | `/swagger/v1/swagger.json` | Spec OpenAPI para geração de clientes |

**Gerar clientes TypeScript/C#:**

```bash
# 1. Rodar a API
dotnet run --project src/Kodiak.PortalDFe.API

# 2. Em outro terminal, rodar o script
.\generate-clients.ps1
```

**Saída:**
- `src/Kodiak.PortalDFe.Client/TypeScript/KodiakPortalDFeClient.ts`
- `src/Kodiak.PortalDFe.Client/CSharp/KodiakPortalDFeClient.cs`

**Nota:** A API roda em HTTP. Para porta diferente:
```bash
.\generate-clients.ps1 -ApiUrl "http://localhost:PORTA"
```

## Configuração

`appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=kodiak_portal_dfe;Username=postgres;Password=..."
  },
  "Storage": {
    "BasePath": "D:\\Dev\\OpenCodeOllama\\Kodiak\\KodiakPortalDFe\\storage"
  }
}
```

## Rodar

```bash
dotnet run --project src/Kodiak.PortalDFe.API
```

A API cria o banco e tabelas automaticamente no primeiro acesso.

- Swagger: `https://localhost:5001/swagger`
- ReDoc: `https://localhost:5001/redoc`

## Roadmap

- [x] API Key por empresa (chave_acesso)
- [x] NSwag para documentação e geração de clientes
- [ ] JWT para autenticação completa
- [ ] Storage S3
- [ ] Frontend (Next.js + React + TypeScript)
- [ ] Armazenamento de boletos
- [ ] Portal/link para clientes baixarem XMLs

## Changelog

### 22/07/2026
- NSwag configurado para documentação OpenAPI 3.0
- Substituído Swashbuckle por NSwag.AspNetCore
- Swagger UI: `/swagger` | ReDoc: `/redoc`
- Script `generate-clients.ps1` para geração de clientes
- Clientes TypeScript (Fetch) e C# gerados em `src/Kodiak.PortalDFe.Client/`

### 21/07/2026
- Autenticação por API Key por empresa implementada
- `IApiKeyValidator` + `ApiKeyValidator` criados
- `ApiKeyAuthenticationHandler` atualizado para validar no DB
- `[Authorize]` no DfeParceiro, `[AllowAnonymous]` no EmpresaKodiak
- `.gitignore` criado (.NET + Next.js/React/TypeScript)
- `README.md` criado
- Contexto do projeto documentado
