using MySqlConnector;

namespace Otel_Sistemi.Data;

public interface IDbConnectionFactory
{
    Task<MySqlConnection> CreateConnectionAsync(int? kullaniciId = null, CancellationToken cancellationToken = default);
}
