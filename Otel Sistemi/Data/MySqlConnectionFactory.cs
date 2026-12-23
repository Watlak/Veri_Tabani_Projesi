using MySqlConnector;

namespace Otel_Sistemi.Data;

public class MySqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public MySqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection bağlantı cümlesi bulunamadı.");
    }

    public async Task<MySqlConnection> CreateConnectionAsync(int? kullaniciId = null, CancellationToken cancellationToken = default)
    {
        var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        // Connection pooling kaynaklı önceki oturumun @app_kullanici_id değerinin sızmasını önler.
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = kullaniciId.HasValue
            ? $"SET @app_kullanici_id = {kullaniciId.Value};"
            : "SET @app_kullanici_id = NULL;";
        await cmd.ExecuteNonQueryAsync(cancellationToken);

        return connection;
    }
}
