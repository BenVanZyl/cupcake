using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Cupcake.Models;

namespace Cupcake.Services;

public class EncryptionService
{
    private readonly byte[] _key;
    private readonly byte[] _iv;

    public EncryptionService(string masterPassword)
    {
        using (var sha256 = SHA256.Create())
        {
            _key = sha256.ComputeHash(Encoding.UTF8.GetBytes(masterPassword));
        }

        using (var md5 = MD5.Create())
        {
            _iv = md5.ComputeHash(Encoding.UTF8.GetBytes(masterPassword));
        }
    }

    public string Encrypt(string plainText)
    {
        using (var aes = Aes.Create())
        {
            aes.Key = _key;
            aes.IV = _iv;

            var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using (var ms = new MemoryStream())
            {
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    using (var sw = new StreamWriter(cs))
                    {
                        sw.Write(plainText);
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }
    }

    public string Decrypt(string cipherText)
    {
        using (var aes = Aes.Create())
        {
            aes.Key = _key;
            aes.IV = _iv;

            var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using (var ms = new MemoryStream(Convert.FromBase64String(cipherText)))
            {
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                {
                    using (var sr = new StreamReader(cs))
                    {
                        return sr.ReadToEnd();
                    }
                }

            }
        }
    }

    public bool MatchesPassword(string password)
    {
        var candidate = new EncryptionService(password);
        return CryptographicOperations.FixedTimeEquals(_key, candidate._key)
            && CryptographicOperations.FixedTimeEquals(_iv, candidate._iv);
    }
}

public class DatabaseService
{
    private string _filePath;
    private EncryptionService? _encryptionService;
    private string? _knownFilePath;
    private string? _knownEncryptedContent;

    public DatabaseService()
    {
        _filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Cupcake",
            "cupcake.json.enc"
        );
    }

    public void SetFilePath(string filePath)
    {
        _filePath = filePath;
    }

    public string GetFilePath()
    {
        return _filePath;
    }

    public void Initialize(string masterPassword)
    {
        _encryptionService = new EncryptionService(masterPassword);
        _knownFilePath = null;
        _knownEncryptedContent = null;
        
        var directory = Path.GetDirectoryName(_filePath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory!);
        }
    }

    public PasswordDatabase LoadDatabase()
    {
        if (_encryptionService == null)
        {
            throw new InvalidOperationException("Database not initialized. Call Initialize first.");
        }

        if (!File.Exists(_filePath))
        {
            _knownFilePath = Path.GetFullPath(_filePath);
            _knownEncryptedContent = null;
            return new PasswordDatabase();
        }

        try
        {
            var encryptedContent = File.ReadAllText(_filePath);
            var decryptedContent = _encryptionService.Decrypt(encryptedContent);
            var database = JsonConvert.DeserializeObject<PasswordDatabase>(decryptedContent)
                ?? new PasswordDatabase();
            _knownFilePath = Path.GetFullPath(_filePath);
            _knownEncryptedContent = encryptedContent;
            return database;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to decrypt or load database. Invalid master password?", ex);
        }
    }

    public void SaveDatabase(PasswordDatabase database)
    {
        if (_encryptionService == null)
        {
            throw new InvalidOperationException("Database not initialized. Call Initialize first.");
        }

        var jsonContent = JsonConvert.SerializeObject(database, Formatting.Indented);
        var encryptedContent = _encryptionService.Encrypt(jsonContent);
        
        var directory = Path.GetDirectoryName(_filePath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory!);
        }

        File.WriteAllText(_filePath, encryptedContent);
        _knownFilePath = Path.GetFullPath(_filePath);
        _knownEncryptedContent = encryptedContent;
    }

    public void ChangeMasterPassword(string currentPassword, string newPassword, PasswordDatabase database)
    {
        if (_encryptionService == null)
        {
            throw new InvalidOperationException("Database not initialized. Call Initialize first.");
        }

        if (!_encryptionService.MatchesPassword(currentPassword))
        {
            throw new InvalidOperationException("The current master password is incorrect.");
        }

        if (string.IsNullOrEmpty(newPassword))
        {
            throw new ArgumentException("The new master password cannot be empty.", nameof(newPassword));
        }

        var path = Path.GetFullPath(_filePath);
        if (!string.Equals(path, _knownFilePath, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("The database location has changed. Open or save the database at this location before changing the master password.");
        }

        var exists = File.Exists(path);
        if ((exists && (_knownEncryptedContent == null || File.ReadAllText(path) != _knownEncryptedContent))
            || (!exists && _knownEncryptedContent != null))
        {
            throw new InvalidOperationException("The database file has changed since it was loaded or saved. Restart the application before changing the master password.");
        }

        var newEncryptionService = new EncryptionService(newPassword);
        var jsonContent = JsonConvert.SerializeObject(database, Formatting.Indented);
        var encryptedContent = newEncryptionService.Encrypt(jsonContent);
        var directory = Path.GetDirectoryName(path)!;
        Directory.CreateDirectory(directory);
        var tempPath = Path.Combine(directory, $".cupcake-{Guid.NewGuid():N}.tmp");
        var tempCreated = false;

        try
        {
            using (var stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                tempCreated = true;
                using (var writer = new StreamWriter(stream, leaveOpen: true))
                {
                    writer.Write(encryptedContent);
                    writer.Flush();
                    stream.Flush(true);
                }
            }

            if (exists)
            {
                File.Replace(tempPath, path, null);
            }
            else
            {
                File.Move(tempPath, path);
            }
            tempCreated = false;

            _encryptionService = newEncryptionService;
            _knownFilePath = path;
            _knownEncryptedContent = encryptedContent;
        }
        finally
        {
            if (tempCreated)
            {
                File.Delete(tempPath);
            }
        }
    }
}
