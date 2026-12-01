using Cupcake.Models;
using Cupcake.Services;

namespace Cupcake.Tests;

public class DatabaseServiceDemo
{
    public static void Demo()
    {
        Console.WriteLine("=== Cupcake Password Manager - Database Demo ===\n");

        // Create a temporary database file
        var testDbPath = Path.Combine(Path.GetTempPath(), "cupcake-test.json.enc");
        var masterPassword = "MySecurePassword123!";

        try
        {
            // 1. Create and initialize database service
            Console.WriteLine("1. Creating database service...");
            var dbService = new DatabaseService();
            dbService.SetFilePath(testDbPath);
            dbService.Initialize(masterPassword);
            Console.WriteLine($"   Database path: {testDbPath}\n");

            // 2. Create a new database with sample entries
            Console.WriteLine("2. Creating sample password entries...");
            var database = new PasswordDatabase();
            
            database.Entries.Add(new PasswordEntry
            {
                Name = "Gmail",
                Username = "john.doe",
                Email = "john.doe@gmail.com",
                Password = "SecurePassword123!",
                Notes = "Main email account"
            });

            database.Entries.Add(new PasswordEntry
            {
                Name = "GitHub",
                Username = "johndoe",
                Email = "john.doe@gmail.com",
                Password = "GitHubToken2024!",
                Notes = "Personal GitHub account"
            });

            database.Entries.Add(new PasswordEntry
            {
                Name = "Twitter",
                Username = "@johndoe",
                Email = "john.doe@gmail.com",
                Password = "TwitterPass456!",
                Notes = "X/Twitter account"
            });

            Console.WriteLine($"   Created {database.Entries.Count} entries\n");

            // 3. Display entries before saving
            Console.WriteLine("3. Displaying entries before encryption:");
            DisplayEntries(database);

            // 4. Save encrypted database
            Console.WriteLine("\n4. Saving encrypted database...");
            dbService.SaveDatabase(database);
            Console.WriteLine("   ✓ Database saved successfully!");

            // 5. Verify file exists and show size
            if (File.Exists(testDbPath))
            {
                var fileInfo = new FileInfo(testDbPath);
                Console.WriteLine($"   File size: {fileInfo.Length} bytes");
                Console.WriteLine($"   File location: {testDbPath}\n");
            }

            // 6. Create new service instance and load database
            Console.WriteLine("5. Creating new service instance and loading database...");
            var dbService2 = new DatabaseService();
            dbService2.SetFilePath(testDbPath);
            dbService2.Initialize(masterPassword);
            var loadedDatabase = dbService2.LoadDatabase();
            Console.WriteLine($"   ✓ Loaded {loadedDatabase.Entries.Count} entries from encrypted file\n");

            // 7. Display loaded entries
            Console.WriteLine("6. Displaying loaded entries (decrypted):");
            DisplayEntries(loadedDatabase);

            // 8. Test wrong password
            Console.WriteLine("\n7. Testing wrong master password...");
            try
            {
                var dbService3 = new DatabaseService();
                dbService3.SetFilePath(testDbPath);
                dbService3.Initialize("WrongPassword");
                dbService3.LoadDatabase();
                Console.WriteLine("   ✗ ERROR: Should have failed!");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("   ✓ Correctly rejected wrong password");
                Console.WriteLine($"   Error message: {ex.Message}\n");
            }

            // 9. Add new entry to loaded database
            Console.WriteLine("8. Adding new entry to loaded database...");
            loadedDatabase.Entries.Add(new PasswordEntry
            {
                Name = "LinkedIn",
                Username = "john-doe",
                Email = "john.doe@gmail.com",
                Password = "LinkedInPass789!",
                Notes = "Professional networking"
            });
            dbService2.SaveDatabase(loadedDatabase);
            Console.WriteLine("   ✓ New entry added and saved\n");

            // 10. Load again to verify persistence
            Console.WriteLine("9. Loading database again to verify persistence...");
            var dbService4 = new DatabaseService();
            dbService4.SetFilePath(testDbPath);
            dbService4.Initialize(masterPassword);
            var finalDatabase = dbService4.LoadDatabase();
            Console.WriteLine($"   ✓ Now have {finalDatabase.Entries.Count} entries\n");
            DisplayEntries(finalDatabase);

            Console.WriteLine("\n=== Demo Complete ===");
            Console.WriteLine($"Test database file: {testDbPath}");
            Console.WriteLine("You can inspect this file - it's encrypted!");

            // Cleanup
            Console.WriteLine("\nCleaning up test file...");
            if (File.Exists(testDbPath))
            {
                File.Delete(testDbPath);
                Console.WriteLine("✓ Test file deleted");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✗ ERROR: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }

    private static void DisplayEntries(PasswordDatabase database)
    {
        if (database.Entries.Count == 0)
        {
            Console.WriteLine("   (No entries)");
            return;
        }

        foreach (var entry in database.Entries)
        {
            Console.WriteLine($"\n   📌 {entry.Name}");
            Console.WriteLine($"      Username: {entry.Username}");
            Console.WriteLine($"      Email: {entry.Email}");
            Console.WriteLine($"      Password: {new string('*', entry.Password.Length)}");
            if (!string.IsNullOrEmpty(entry.Notes))
            {
                Console.WriteLine($"      Notes: {entry.Notes}");
            }
            Console.WriteLine($"      Created: {entry.CreatedAt:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"      Updated: {entry.UpdatedAt:yyyy-MM-dd HH:mm:ss}");
        }
    }
}
