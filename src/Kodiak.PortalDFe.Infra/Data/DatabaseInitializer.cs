using Npgsql;

namespace Kodiak.PortalDFe.Infra.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(string connectionString)
    {
        var masterConnectionString = connectionString
            .Replace("Database=kodiak_portal_dfe", "Database=postgres");

        await using var masterConnection = new NpgsqlConnection(masterConnectionString);
        await masterConnection.OpenAsync();

        var checkDbSql = "SELECT 1 FROM pg_database WHERE datname = 'kodiak_portal_dfe'";
        await using var checkCmd = new NpgsqlCommand(checkDbSql, masterConnection);
        var exists = await checkCmd.ExecuteScalarAsync();

        if (exists == null)
        {
            var createDbSql = "CREATE DATABASE kodiak_portal_dfe";
            await using var createCmd = new NpgsqlCommand(createDbSql, masterConnection);
            await createCmd.ExecuteNonQueryAsync();
        }

        await masterConnection.CloseAsync();

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        var createEmpresaKodiakSql = """
            CREATE TABLE IF NOT EXISTS empresa_kodiak (
                id_empresa_kodiak UUID PRIMARY KEY,
                cnpj_empresa_kodiak VARCHAR(100) NOT NULL UNIQUE,
                razao_empresa_kodiak VARCHAR(500) NOT NULL,
                data_cadastro TIMESTAMP NOT NULL DEFAULT NOW(),
                chave_acesso VARCHAR(500),
                ativa BOOLEAN DEFAULT TRUE
            )
            """;

        await using var cmd1 = new NpgsqlCommand(createEmpresaKodiakSql, connection);
        await cmd1.ExecuteNonQueryAsync();

        var createDfeParceiroSql = """
            CREATE TABLE IF NOT EXISTS dfe_parceiro (
                id_dfe_parceiro UUID PRIMARY KEY,
                data_id_dfe_parceiro TIMESTAMP DEFAULT NOW(),
                cnpj_empresa_kodiak VARCHAR(100) NOT NULL,
                cnpj_parceiro_cliente VARCHAR(100) NOT NULL,
                modelo INTEGER NOT NULL,
                serie INTEGER NOT NULL,
                numero INTEGER NOT NULL,
                valor_documento NUMERIC(18,2) DEFAULT 0.00,
                data_emissao TIMESTAMP NOT NULL,
                cancelada BOOLEAN DEFAULT FALSE,
                chave_dfe VARCHAR(100) NOT NULL,
                data_log TIMESTAMP NOT NULL DEFAULT NOW(),
                data_visualizacao TIMESTAMP,
                ip_visualizacao VARCHAR(100),
                hash BYTEA NOT NULL
            )
            """;

        await using var cmd2 = new NpgsqlCommand(createDfeParceiroSql, connection);
        await cmd2.ExecuteNonQueryAsync();

        var createIndexesSql = """
            CREATE INDEX IF NOT EXISTS idx_dfe_parceiro_cnpj_empresa 
            ON dfe_parceiro(cnpj_empresa_kodiak);
            
            CREATE INDEX IF NOT EXISTS idx_dfe_parceiro_chave_dfe 
            ON dfe_parceiro(chave_dfe);
            
            CREATE INDEX IF NOT EXISTS idx_dfe_parceiro_data_emissao 
            ON dfe_parceiro(data_emissao);
            
            CREATE INDEX IF NOT EXISTS idx_dfe_parceiro_cnpj_parceiro 
            ON dfe_parceiro(cnpj_parceiro_cliente);
        """;

        await using var cmd3 = new NpgsqlCommand(createIndexesSql, connection);
        await cmd3.ExecuteNonQueryAsync();

        await connection.CloseAsync();
    }
}
