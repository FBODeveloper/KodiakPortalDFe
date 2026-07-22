### PROJETO: Portal DFe Kodiak
 - Será responsável por armazenar os xml dos parceiros do sistema KodiakERP, onde eles vão enviar via api a ser criada seus arquivos XML, e seus
   clientes vão poder acessar, posteriormente um portal ou mesmo um link que receberão por e-mail, para baixar o XML em questão. No futuro vamos implementar
   o armazenamento do boleto bancário também.
    
### Inicialmente o projeto é apenas backend via api .net 10.
### No futuro faremos o frontend.

### Status Atual (22/07/2026):
- Backend completo com Clean Architecture (Core, UseCases, Infra, API)
- Autenticação por API Key por empresa implementada
- CRUD de empresas (empresa_kodiak) funcionando
- Envio e consulta de XMLs (dfe_parceiro) com storage local + GZip
- NSwag configurado (Swagger UI, ReDoc, geração de clientes)
- Clientes TypeScript e C# gerados automaticamente
- Git inicializado com .gitignore e README.md

### Próximos passos:
- JWT para autenticação completa
- Storage S3
- Frontend (Next.js + React + TypeScript) usando clientes gerados
- Armazenamento de boletos
- Portal/link para clientes baixarem XMLs