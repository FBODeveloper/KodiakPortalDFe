using Dapper;
using Kodiak.PortalDFe.Core.Entities;
using Kodiak.PortalDFe.Core.Interfaces;

namespace Kodiak.PortalDFe.Infra.Data.Repositories;

public class DfeParceiroRepository : IDfeParceiroRepository
{
    private readonly string _connectionString;

    public DfeParceiroRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<DfeParceiro?> GetByIdAsync(Guid id)
    {
        using var connection = DapperConfig.CreateConnection(_connectionString);
        const string sql = """
            SELECT id_dfe_parceiro AS IdDfeParceiro,
                   data_id_dfe_parceiro AS DataIdDfeParceiro,
                   cnpj_empresa_kodiak AS CnpjEmpresaKodiak,
                   cnpj_parceiro_cliente AS CnpjParceiroCliente,
                   modelo AS Modelo,
                   serie AS Serie,
                   numero AS Numero,
                   valor_documento AS ValorDocumento,
                   data_emissao AS DataEmissao,
                   cancelada AS Cancelada,
                   chave_dfe AS ChaveDfe,
                   data_log AS DataLog,
                   data_visualizacao AS DataVisualizacao,
                   ip_visualizacao AS IpVisualizacao,
                   hash AS Hash
            FROM dfe_parceiro
            WHERE id_dfe_parceiro = @Id
            """;
        return await connection.QueryFirstOrDefaultAsync<DfeParceiro>(sql, new { Id = id });
    }

    public async Task<IEnumerable<DfeParceiro>> GetByCnpjEmpresaAsync(string cnpjEmpresa)
    {
        using var connection = DapperConfig.CreateConnection(_connectionString);
        const string sql = """
            SELECT id_dfe_parceiro AS IdDfeParceiro,
                   data_id_dfe_parceiro AS DataIdDfeParceiro,
                   cnpj_empresa_kodiak AS CnpjEmpresaKodiak,
                   cnpj_parceiro_cliente AS CnpjParceiroCliente,
                   modelo AS Modelo,
                   serie AS Serie,
                   numero AS Numero,
                   valor_documento AS ValorDocumento,
                   data_emissao AS DataEmissao,
                   cancelada AS Cancelada,
                   chave_dfe AS ChaveDfe,
                   data_log AS DataLog,
                   data_visualizacao AS DataVisualizacao,
                   ip_visualizacao AS IpVisualizacao,
                   hash AS Hash
            FROM dfe_parceiro
            WHERE cnpj_empresa_kodiak = @CnpjEmpresaKodiak
            ORDER BY data_emissao DESC
            """;
        return await connection.QueryAsync<DfeParceiro>(sql, new { CnpjEmpresaKodiak = cnpjEmpresa });
    }

    public async Task<Guid> CreateAsync(DfeParceiro dfe)
    {
        using var connection = DapperConfig.CreateConnection(_connectionString);
        const string sql = """
            INSERT INTO dfe_parceiro (id_dfe_parceiro, data_id_dfe_parceiro, cnpj_empresa_kodiak, cnpj_parceiro_cliente, 
                                     modelo, serie, numero, valor_documento, data_emissao, cancelada, chave_dfe, data_log, hash)
            VALUES (@IdDfeParceiro, @DataIdDfeParceiro, @CnpjEmpresaKodiak, @CnpjParceiroCliente,
                    @Modelo, @Serie, @Numero, @ValorDocumento, @DataEmissao, @Cancelada, @ChaveDfe, @DataLog, @Hash)
            RETURNING id_dfe_parceiro
            """;
        return await connection.ExecuteScalarAsync<Guid>(sql, dfe);
    }

    public async Task UpdateAsync(DfeParceiro dfe)
    {
        using var connection = DapperConfig.CreateConnection(_connectionString);
        const string sql = """
            UPDATE dfe_parceiro
            SET data_visualizacao = @DataVisualizacao,
                ip_visualizacao = @IpVisualizacao
            WHERE id_dfe_parceiro = @IdDfeParceiro
            """;
        await connection.ExecuteAsync(sql, dfe);
    }
}
