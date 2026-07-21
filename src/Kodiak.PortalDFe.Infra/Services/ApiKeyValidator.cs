using Dapper;
using Kodiak.PortalDFe.Core.Entities;
using Kodiak.PortalDFe.Core.Interfaces;
using Kodiak.PortalDFe.Infra.Data;

namespace Kodiak.PortalDFe.Infra.Services;

public class ApiKeyValidator : IApiKeyValidator
{
    private readonly string _connectionString;

    public ApiKeyValidator(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<EmpresaKodiak?> ValidateAsync(string apiKey)
    {
        using var connection = DapperConfig.CreateConnection(_connectionString);
        const string sql = """
            SELECT id_empresa_kodiak AS IdEmpresaKodiak,
                   cnpj_empresa_kodiak AS CnpjEmpresaKodiak,
                   razao_empresa_kodiak AS RazaoEmpresaKodiak,
                   data_cadastro AS DataCadastro,
                   chave_acesso AS ChaveAcesso,
                   ativa AS Ativa
            FROM empresa_kodiak
            WHERE chave_acesso = @ApiKey AND ativa = true
            """;
        return await connection.QueryFirstOrDefaultAsync<EmpresaKodiak>(sql, new { ApiKey = apiKey });
    }
}
