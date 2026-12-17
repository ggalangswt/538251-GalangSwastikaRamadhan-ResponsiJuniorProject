using System.Security.Cryptography;
using System.Text;

namespace ResponsiJuniorProject.Data;

internal static class LocalDatabasePassword
{
    private static readonly string PasswordPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DevTrack", "postgres-password.bin");

    public static string? Read()
    {
        try
        {
            byte[] encrypted = File.ReadAllBytes(PasswordPath);
            byte[] password = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
            try
            {
                return Encoding.UTF8.GetString(password);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(password);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or CryptographicException)
        {
            return null;
        }
    }

    public static void Save(string value)
    {
        byte[] password = Encoding.UTF8.GetBytes(value);
        try
        {
            byte[] encrypted = ProtectedData.Protect(password, null, DataProtectionScope.CurrentUser);
            Directory.CreateDirectory(Path.GetDirectoryName(PasswordPath)!);
            File.WriteAllBytes(PasswordPath, encrypted);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(password);
        }
    }
}
