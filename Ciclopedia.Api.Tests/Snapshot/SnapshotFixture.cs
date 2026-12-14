using System;
using System.Collections.Generic;
using System.Text;
using Ciclopedia.Migrations;
using DbUp;
using Npgsql;
using System.Reflection;
using Ciclopedia.Api.Tests.Integracao;


namespace Ciclopedia.Api.Tests.Snapshot
{
    public class SnapshotFixture : IAsyncLifetime
    {
        public string ConnectionString { get; private set; } = "";
        public ApiTesteFactory Fabrica { get; private set; } = null!;
        public ValueTask DisposeAsync()
        {
            return Fabrica.DisposeAsync();
        }

        async ValueTask IAsyncLifetime.InitializeAsync()
        {
            var cs = Environment.GetEnvironmentVariable("ConnectionStrings__Ciclopedia");

            if (cs == null)
            {
                throw new InvalidOperationException("Variável de ambiente 'ConnectionStrings__Ciclopedia' não encontrada.");
            }

            var montador = new NpgsqlConnectionStringBuilder(cs);

            montador.Database = "ciclopedia_snapshot";
            ConnectionString = montador.ConnectionString;
            var newDatabase = new NpgsqlConnectionStringBuilder(ConnectionString).Database;

            if (newDatabase == null)
            {
                throw new InvalidOperationException("A connection string não tem nome de banco.");
            }

            if (!newDatabase.EndsWith("_snapshot"))
            {
                throw new InvalidOperationException($"Recusado: o banco '{newDatabase}' não termina em '_snapshot'.");
            }

            DropDatabase.For.PostgresqlDatabase(ConnectionString);
            EnsureDatabase.For.PostgresqlDatabase(ConnectionString);
            var resultado = Migrador.CriarMotor(ConnectionString).PerformUpgrade();

            if (!resultado.Successful)
            {
                throw new InvalidOperationException("Falha ao migrar o banco de snapshot.", resultado.Error);
            }

            var caminho = Path.Combine(AppContext.BaseDirectory, "Snapshot", "dados_reais.sql");
            var sql = await File.ReadAllTextAsync(caminho);

            await using var conn = new NpgsqlConnection(ConnectionString);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn) { CommandTimeout = 120 };
            await cmd.ExecuteNonQueryAsync();

            Fabrica = new ApiTesteFactory(ConnectionString);

        }


    }
}

