# Kodiak Portal DFe

API para armazenamento e distribuição de Documentos Fiscais Eletrônicos (NFe) e Boletos de empresas que utilizam o KodiakERP para seus clientes.

## Stack

- **Backend:** .NET 10, Dapper, Npgsql
- **Banco:** PostgreSQL 18
- **Auth:** API Key por empresa
- **Storage:** Local (GZip) → futuro S3
- **Docs:** Swagger/OpenAPI

## Estrutura

```
src/
├── Kodiak.PortalDFe.API/           # Controllers, Middleware, Program.cs
├── Kodiak.PortalDFe.Core/          # Entities, DTOs, Interfaces
├── Kodiak.PortalDFe.Infra/         # Repositórios, Services, Storage
└── Kodiak.PortalDFe.UseCases/      # Lógica de negócio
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

Swagger: `https://localhost:5001/swagger`

## Roadmap

- [ ] JWT para autenticação completa
- [ ] Storage S3
- [ ] Frontend (Next.js + React + TypeScript)
- [ ] Armazenamento de boletos
- [ ] Portal/link para clientes baixarem XMLs
