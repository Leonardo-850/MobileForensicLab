using Microsoft.Data.Sqlite;

namespace MFL.Infrastructure.Persistence;

public static class SqliteProviderGuard
{
    private static readonly Lazy<string> Verification =
        new(VerifyProvider);

    public static string EnsureReady()
    {
        return Verification.Value;
    }

    private static string VerifyProvider()
    {
        SQLitePCL.Batteries_V2.Init();

        using var connection = new SqliteConnection(
            "Data Source=:memory:;Pooling=False");

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText =
            "SELECT sqlite3mc_version();";

        string? version =
            Convert.ToString(command.ExecuteScalar());

        if (string.IsNullOrWhiteSpace(version))
        {
            throw new InvalidOperationException(
                "Motor criptografico no disponible.");
        }

        command.CommandText = "PRAGMA cipher;";

        string? cipher =
            Convert.ToString(command.ExecuteScalar());

        if (!string.Equals(
            cipher,
            "chacha20",
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "El algoritmo de cifrado no es el esperado.");
        }

        command.CommandText = "PRAGMA hmac_check;";

        long authenticationCheck =
            Convert.ToInt64(command.ExecuteScalar());

        if (authenticationCheck != 1)
        {
            throw new InvalidOperationException(
                "Verificacion criptografica deshabilitada.");
        }

        return version;
    }
}