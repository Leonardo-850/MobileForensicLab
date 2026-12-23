using System.Security.Cryptography;

namespace MFL.Infrastructure.Security;

internal static class DatabaseKeyStore
{
    internal static string RootPath
    {
        get
        {
            string localAppData = Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData);

            if (string.IsNullOrWhiteSpace(localAppData))
            {
                throw new InvalidOperationException(
                    "No se encontro el almacenamiento local.");
            }

            return Path.Combine(
                localAppData, "MobileForensicLab", "Lab");
        }
    }

    internal static string DatabasePath =>
        Path.Combine(RootPath, "Database", "mfl-lab.db");

    private static string KeyPath =>
        Path.Combine(RootPath, "Keys", "database.dpapi");

    internal static byte[] GetOrCreateKey()
    {
        if (!OperatingSystem.IsWindows())
        {
            throw new PlatformNotSupportedException(
                "Se requiere un entorno Windows.");
        }

        Directory.CreateDirectory(
            Path.GetDirectoryName(KeyPath)!);

        // Recuperar una clave existente.
        if (PathExists(KeyPath))
        {
            using var stream = new FileStream(
                KeyPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);

            if (stream.Length <= 0 || stream.Length > 65536)
            {
                throw new InvalidDataException(
                    "El archivo de clave protegida no es valido.");
            }

            byte[] protectedKey = new byte[(int)stream.Length];

            stream.ReadExactly(protectedKey);

            byte[] key = ProtectedData.Unprotect(
                protectedKey,
                null,
                DataProtectionScope.CurrentUser);

            if (key.Length != 32)
            {
                CryptographicOperations.ZeroMemory(key);

                throw new CryptographicException(
                    "Longitud de clave no valida.");
            }

            return key;
        }

        // No generar una nueva clave si ya existe una BD.
        if (PathExists(DatabasePath) ||
            PathExists(DatabasePath + "-wal") ||
            PathExists(DatabasePath + "-shm") ||
            PathExists(DatabasePath + "-journal"))
        {
            throw new InvalidOperationException(
                "Existe una base de datos sin una clave disponible.");
        }

        // Generar una clave criptografica de 256 bits.
        byte[] newKey = RandomNumberGenerator.GetBytes(32);

        string temporaryPath =
            KeyPath + "." + Guid.NewGuid().ToString("N") + ".tmp";

        try
        {
            byte[] protectedKey = ProtectedData.Protect(
                newKey,
                null,
                DataProtectionScope.CurrentUser);

            using (var stream = new FileStream(
                temporaryPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None))
            {
                stream.Write(protectedKey);
                stream.Flush(flushToDisk: true);
            }

            // Nunca sobrescribir una clave existente.
            File.Move(
                temporaryPath,
                KeyPath,
                overwrite: false);

            return newKey;
        }
        catch
        {
            CryptographicOperations.ZeroMemory(newKey);
            throw;
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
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