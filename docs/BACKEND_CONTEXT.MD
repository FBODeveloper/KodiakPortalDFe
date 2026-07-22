# Projeto Kodiak Portal DFe
* Objetivo: Armazenar e distribuir NFe e Boletos de empresas que utilizam o KodiakERP para seus clientes.

# Linguagem
 - .net 10 com dapper e npgsql, não usar entity framework.
 
# Estrutura
- clean architecture (tome cuidade e use sempre o necessário)
- autenticação via apikey por empresa (campo `chave_acesso` na tabela `empresa_kodiak`)
- gerar documentação com swagger
- design pattern
- separar os projetos em core, usecases, infra e api

# Banco de Dados
- **SGBD:** PostgreSQL 18
- **Conexão:** localhost:5432
- **Usuário:** postgres
- **Senha:** 123!asd
- **Database:** kodiak_portal_dfe
- **Schema:** snake_case, tabelas e colunas no singular
- **Permissão:** agents tem permissão de criar e manipular o banco de dados como quiser, sempre com solicitação.

## Autenticação
- **Método:** API Key por empresa via header `X-Api-Key`
- **Validação:** `ApiKeyValidator` consulta `empresa_kodiak` onde `chave_acesso = @key AND ativa = true`
- **Claims setadas:** `cnpj_empresa`, `Name` (razão social), `AuthenticationMethod`
- **Rotas EmpresaKodiak:** `[AllowAnonymous]` — acesso livre para cadastro/gestão
- **Rotas DfeParceiro:** `[Authorize]` — exigem API key válida
- **Arquivos:** `IApiKeyValidator` (Core/Interfaces), `ApiKeyValidator` (Infra/Services), `ApiKeyAuthenticationHandler` (API/Middleware)

## Convenções de Código

### SQL/PostgreSQL
- snake_case para nomes de tabelas e colunas
- PKs: `id` UUID
- FKs: `id_tabela`

### C# (PascalCase)
- Classes: ParceiroCRM, HistoricoContato
- Privados: _databaseService, _repository
- Interfaces: IParceiroRepository, ILeadService
- DTOs: ParceiroDTO, LeadDTO
- Repository: ParceiroRepository, LeadRepository
- Service: LeadService

### Mapeamento Dapper
- `DapperConfig.cs` com `CustomPropertyTypeMap` + `ToPascalCase` para mapear automaticamente snake_case (banco) → PascalCase (C#)
- **Dapper bug crítico**: DTOs sem type map — aliases SQL devem ser PascalCase. Entidades usam type map automático com snake_case
- `DateOnlyTypeHandler` para DateOnly no Dapper

### Entidades e Tabelas
### empresa_kodiak
 - 'id_empresa_kodiak' uuid PK,
 - 'cnpj_empresa_kodiak' varchar(100) not null unique,
 - 'razao_empresa_kodiak' varchar(500) not null,
 - 'data_cadastro' timestamp not null default now(),
 - 'chave_acesso' varchar(500) — usada como API Key da empresa para autenticação
 - 'ativa' boolean default true 
 
 ### dfe_parceiro (pk: id_dfe_parceiro)
 - 'id_dfe_parceiro' UUID
 - 'data_id_dfe_parceiro' timestamp default now()
 - 'cnpj_empresa_kodiak' varchar(100) not null,
 - 'cnpj_parceiro_cliente' varchar(100) not null,
 - 'modelo' integer not null,
 - 'serie' integer not null,
 - 'numero' integer not null,
 - 'valor_documento' numeric(18,2) default 0.00,
 - 'data_emissao' timestamp not null,
 - 'cancelada' boolean default false,
 - 'chave_dfe' varchar(100) not null,
 - 'data_log' timestamp not null default now(),
 - 'data_visualizacao' timestamp,
 - 'ip_visualizacao' varchar(100),
 - 'hash' bytea NOT NULL
 ** o xml do arquivo DFe será armazenado no storage inicialmente no próprio computador depois será um S3. Separar as pastas por cnpj_empresa_kodiak.
 ** Criar índices necessários para uso performatico dessa tabela.
 
 ### Endpoints Implementados
 **EmpresaKodiak (AllowAnonymous):**
 - `POST /api/EmpresaKodiak` — cadastrar empresa
 - `GET /api/EmpresaKodiak` — listar todas
 - `GET /api/EmpresaKodiak/{id}` — buscar por ID
 - `PUT /api/EmpresaKodiak/{id}` — atualizar
 - `PATCH /api/EmpresaKodiak/{id}/toggle` — ativar/inativar

 **DfeParceiro (Authorize — header X-Api-Key):**
 - `POST /api/DfeParceiro` — enviar XML (salva metadata no DB + arquivo .gz no storage)
 - `GET /api/DfeParceiro/{id}` — recuperar XML descompactado

 **Outros:**
 - `GET /health` — health check

 ### Storage
 - Local: `LocalFileStorageService` salva XMLs compactados com GZip
 - Estrutura: `{BasePath}/{cnpj_empresa}/{chave_dfe}.xml.gz`
 - Futuro: migração para S3

---

## Histórico de Sessões

### Sessão 21/07/2026 — Autenticação por API Key
**O que foi feito:**
1. Criado `IApiKeyValidator` em `Core/Interfaces` — interface com `ValidateAsync(apiKey)`
2. Criado `ApiKeyValidator` em `Infra/Services` — consulta `empresa_kodiak` por `chave_acesso` e `ativa = true`
3. Atualizado `ApiKeyAuthenticationHandler` — injeta `IApiKeyValidator`, valida no DB, seta claims `cnpj_empresa`, `Name`, `AuthenticationMethod`
4. Atualizado `Program.cs` — registra `IApiKeyValidator` + `AddAuthorization` com policy padrão
5. Adicionado `[Authorize]` no `DfeParceiroController`
6. Adicionado `[AllowAnonymous]` no `EmpresaKodiakController`
7. Criado `.gitignore` para .NET + Next.js/React/TypeScript
8. Criado `README.md` com documentação completa do projeto
9. Atualizado `BACKEND_CONTEXT.MD` com autenticação e endpoints

**Decisões tomadas:**
- Optou-se por API Key por empresa (campo `chave_acesso`) em vez de JWT por enquanto
- Rotas de gestão de empresas ficam abertas (AllowAnonymous), rotas de DFe exigem auth
- Serviço dedicado `IApiKeyValidator` injetado no handler em vez de usar repositório direto

### Sessão 22/07/2026 — NSwag para Documentação
**O que foi feito:**
1. Instalado `NSwag.AspNetCore` + `NSwag.MSBuild`
2. Removido `Swashbuckle.AspNetCore` (substituído por NSwag)
3. Atualizado `Program.cs` — configuração NSwag com segurança ApiKey
4. Criado `nswag.json` — config para geração de clientes TypeScript e C#
5. Criado `generate-clients.ps1` — script para gerar clientes a partir da API rodando
6. Criadas pastas `src/Kodiak.PortalDFe.Client/TypeScript` e `CSharp`
7. Atualizado `README.md` com documentação NSwag

**UIs disponíveis:**
- Swagger UI: `/swagger`
- ReDoc: `/redoc`
- OpenAPI JSON: `/swagger/v1/swagger.json`

**Geração de clientes:**
- Script `generate-clients.ps1` gera clientes TypeScript e C# a partir da API rodando
- Config em `src/Kodiak.PortalDFe.API/nswag.json`
- API roda em HTTP (porta 5019), script ignora SSL para dev
- Comando: `.\generate-clients.ps1` ou `.\generate-clients.ps1 -ApiUrl "http://localhost:PORTA"`