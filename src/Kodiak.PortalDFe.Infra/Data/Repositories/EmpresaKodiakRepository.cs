using Dapper;
using Kodiak.PortalDFe.Core.Entities;
using Kodiak.PortalDFe.Core.Interfaces;

namespace Kodiak.PortalDFe.Infra.Data.Repositories;

public class EmpresaKodiakRepository : IEmpresaKodiakRepository
{
    private readonly string _connectionString;

    public EmpresaKodiakRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<EmpresaKodiak?> GetByIdAsync(Guid id)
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
            WHERE id_empresa_kodiak = @Id
            """;
        return await connection.QueryFirstOrDefaultAsync<EmpresaKodiak>(sql, new { Id = id });
    }

    public async Task<IEnumerable<EmpresaKodiak>> GetAllAsync()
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
            ORDER BY razao_empresa_kodiak
            """;
        return await connection.QueryAsync<EmpresaKodiak>(sql);
    }

    public async Task<EmpresaKodiak?> GetByCnpjAsync(string cnpj)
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
            WHERE cnpj_empresa_kodiak = @Cnpj
            """;
        return await connection.QueryFirstOrDefaultAsync<EmpresaKodiak>(sql, new { Cnpj = cnpj });
    }

    public async Task<Guid> CreateAsync(EmpresaKodiak empresa)
    {
        using var connection = DapperConfig.CreateConnection(_connectionString);
        const string sql = """
            INSERT INTO empresa_kodiak (id_empresa_kodiak, cnpj_empresa_kodiak, razao_empresa_kodiak, data_cadastro, chave_acesso, ativa)
            VALUES (@IdEmpresaKodiak, @CnpjEmpresaKodiak, @RazaoEmpresaKodiak, @DataCadastro, @ChaveAcesso, @Ativa)
            RETURNING id_empresa_kodiak
            """;
        return await connection.ExecuteScalarAsync<Guid>(sql, empresa);
    }

    public async Task UpdateAsync(EmpresaKodiak empresa)
    {
        using var connection = DapperConfig.CreateConnection(_connectionString);
        const string sql = """
            UPDATE empresa_kodiak
            SET cnpj_empresa_kodiak = @CnpjEmpresaKodiak,
                razao_empresa_kodiak = @RazaoEmpresaKodiak,
                chave_acesso = @ChaveAcesso,
                ativa = @Ativa
            WHERE id_empresa_kodiak = @IdEmpresaKodiak
            """;
        await connection.ExecuteAsync(sql, empresa);
    }

    public async Task ToggleAsync(Guid id, bool ativa)
    {
        using var connection = DapperConfig.CreateConnection(_connectionString);
        const string sql = """
            UPDATE empresa_kodiak
            SET ativa = @Ativa
            WHERE id_empresa_kodiak = @Id
            """;
        await connection.ExecuteAsync(sql, new { Id = id, Ativa = ativa });
    }
}
