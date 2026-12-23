using System.Security.Cryptography;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MFL.Infrastructure.Security;

namespace MFL.Infrastructure.Persistence;

public static class LabDatabaseInitializer
{
    public static void InitializeAndVerify()
    {
        SqliteProviderGuard.EnsureReady();

        string databasePath = DatabaseKeyStore.DatabasePath;

        bool exists = PathExists(databasePath);

        if (exists)
        {
            VerifyEncryptedHeader(databasePath);
        }

        byte[] key = DatabaseKeyStore.GetOrCreateKey();

        try
        {
            Directory.CreateDirectory(
                Path.GetDirectoryName(databasePath)!);

            // Reservar el archivo sin sobrescribir uno existente.
            if (!exists)
            {
                using var reservation = new FileStream(
                    databasePath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None);
            }

            using var connection = CreateConnection(
                databasePath,
                key,
                SqliteOpenMode.ReadWrite);

            connection.Open();

            VerifyCipher(connection);

            var options =
                new DbContextOptionsBuilder<MflDbContext>()
                    .UseSqlite(connection)
                    .Options;

            using var context = new MflDbContext(options);

            if (!context.Database.GetMigrations().Any())
            {
                throw new InvalidOperationException(
                    "No existen migraciones disponibles.");
            }

            if (exists &&
                !context.Database.GetAppliedMigrations().Any())
            {
                throw new InvalidOperationException(
                    "La base existente no tiene un historial valido.");
            }

            // Aplicar las migraciones con la conexion cifrada.
            context.Database.Migrate();
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
        }

        VerifyEncryptedHeader(databasePath);

        // Recuperar nuevamente la clave protegida por DPAPI.
        byte[] recoveredKey =
            DatabaseKeyStore.GetOrCreateKey();

        try
        {
            ReadDatabase(databasePath, recoveredKey);

            // Verificar que no pueda abrirse sin clave.
            VerifyRejected(databasePath, null);

            // Verificar que una clave incorrecta sea rechazada.
            byte[] wrongKey =
                RandomNumberGenerator.GetBytes(32);

            try
            {
                VerifyRejected(databasePath, wrongKey);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(wrongKey);
            }
        }
        finally
        {
            CryptographicOperations.ZeroMemory(recoveredKey);
        }
    }

    private static SqliteConnection CreateConnection(
        string path,
        byte[]? key,
        SqliteOpenMode mode)
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = mode,
            Pooling = false,
            ForeignKeys = true
        };

        if (key is not null)
        {
            builder.Password = Convert.ToHexString(key);
        }

        return new SqliteConnection(builder.ToString());
    }

    private static void VerifyCipher(
        SqliteConnection connection)
    {
        using var command = connection.CreateCommand();

        command.CommandText = "PRAGMA cipher;";

        string? cipher =
            Convert.ToString(command.ExecuteScalar());

        if (!string.Equals(
            cipher,
            "chacha20",
            StringComparison.OrdinalIgnoreCase))
        {
            throw new CryptographicException(
                "Algoritmo de cifrado no autorizado.");
        }

        command.CommandText = "PRAGMA hmac_check;";

        if (Convert.ToInt64(command.ExecuteScalar()) != 1)
        {
            throw new CryptographicException(
                "Verificacion criptografica deshabilitada.");
        }
    }

    private static void VerifyEncryptedHeader(string path)
    {
        using var stream = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read);

        Span<byte> header = stackalloc byte[16];

        stream.ReadExactly(header);

        if (header.SequenceEqual("SQLite format 3\0"u8))
        {
            throw new CryptographicException(
                "Se detecto una base de datos sin cifrar.");
        }
    }

    private static void ReadDatabase(
        string path,
        byte[]? key)
    {
        using var connection = CreateConnection(
            path,
            key,
            SqliteOpenMode.ReadOnly);

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText =
            "SELECT COUNT(*) FROM \"Cases\";";

        _ = command.ExecuteScalar();
    }

    private static void VerifyRejected(
        string path,
        byte[]? key)
    {
        try
        {
            ReadDatabase(path, key);
        }
        catch (SqliteException ex)
            when (ex.SqliteErrorCode is 11 or 26)
        {
            return;
        }

        throw new CryptographicException(
            "La base permitio un acceso sin la clave correcta.");
    }

    private static bool PathExists(string path)
    {
        try
        {
            _ = File.GetAttributes(path);
            return true;
        }
        catch (FileNotFoundException)
        {
            return false;
        }
        catch (DirectoryNotFoundException)
        {
            return false;
        }
    }
}