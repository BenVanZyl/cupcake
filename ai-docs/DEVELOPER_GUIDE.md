# Cupcake Password Manager - Developer Guide

## Project Overview

Cupcake is a secure Windows password manager application built with .NET 10 and Windows Forms. It stores password entries in an encrypted JSON file with customizable location.

## Architecture

### Project Structure

```
Cupcake/
├── Cupcake.csproj                # Project file (net10.0-windows)
├── Program.cs                     # Application entry point
├── Form1.cs/Form1.Designer.cs    # Main password manager UI
├── LoginForm.cs/LoginForm.Designer.cs          # Authentication dialog
├── EntryForm.cs/EntryForm.Designer.cs          # Add/Edit password entry dialog
├── SettingsForm.cs/SettingsForm.Designer.cs    # Settings dialog
├── Models/
│   ├── PasswordEntry.cs          # Individual password record
│   └── PasswordDatabase.cs       # Collection of password entries
├── Services/
│   └── DatabaseService.cs        # Encryption & storage logic
└── Tests/
    └── DatabaseServiceDemo.cs    # Demo class (non-executable)
```

## Key Components

### Models

#### PasswordEntry
Represents a single password record with the following fields:
- **Id**: Unique identifier (auto-generated GUID)
- **Name**: Display name of the account (e.g., "Gmail", "Twitter")
- **Username**: Login username
- **Email**: Associated email address
- **Password**: The encrypted password
- **Notes**: Additional notes or hints
- **CreatedAt**: Timestamp of creation
- **UpdatedAt**: Timestamp of last modification

#### PasswordDatabase
Container for all password entries:
- **Entries**: List<PasswordEntry> - All stored password records

### Services

#### EncryptionService
Handles AES-256 encryption/decryption:

**Key Features:**
- **Algorithm**: AES-256 (Advanced Encryption Standard)
- **Key Derivation**: SHA256 hash of master password
- **IV Derivation**: MD5 hash of master password
- **Encoding**: Base64 encoding of encrypted bytes

**Methods:**
- `Encrypt(string plainText) → string`: Encrypts plain text to Base64-encoded cipher
- `Decrypt(string cipherText) → string`: Decrypts Base64-encoded cipher to plain text

#### DatabaseService
Manages loading, saving, and accessing encrypted password database:

**Configuration:**
- **Default Location**: `%APPDATA%\Cupcake\cupcake.json.enc`
- **Customizable**: Users can change location via Settings

**Methods:**
- `Initialize(string masterPassword)`: Initialize with master password
- `SetFilePath(string filePath)`: Change database file location
- `GetFilePath() → string`: Get current database file location
- `LoadDatabase() → PasswordDatabase`: Load and decrypt database
- `SaveDatabase(PasswordDatabase db)`: Encrypt and save database

### UI Forms

#### LoginForm
**Purpose**: Authenticate user with master password on startup
**Controls**:
- Title label
- Password input (masked)
- Login button
- Info label

**Flow**:
1. User enters master password
2. Calls `DatabaseService.Initialize(password)`
3. Attempts to load database to verify password
4. Returns `DialogResult.OK` if successful

#### Form1 (Main Window)
**Purpose**: Main password manager interface
**Key Features**:
- Menu bar (File → Settings, Exit)
- Toolbar (Add, Edit, Delete, Refresh)
- ListView displaying all entries with columns:
  - Name
  - Username
  - Email
  - Notes
  - Created (timestamp)
  - Modified (timestamp)
- Status bar

**Operations**:
- **Add Entry**: Create new password entry
- **Edit Entry**: Modify existing entry (double-click or Edit button)
- **Delete Entry**: Remove entry with confirmation
- **Settings**: Change database file location
- **Refresh**: Reload from disk

#### EntryForm
**Purpose**: Add or edit a password entry
**Controls**:
- Name (TextBox)
- Username (TextBox)
- Email (TextBox)
- Password (TextBox, masked with show/hide checkbox)
- Notes (Multiline TextBox)
- Save and Cancel buttons

**Validation**:
- Name and Password are required fields
- Empty fields show validation error

#### SettingsForm
**Purpose**: Configure application settings
**Current Settings**:
- Database file location (browse dialog)

**Future Settings**:
- Auto-lock timeout
- Master password change
- Database backup location

## Encryption Details

### Process Flow

#### Saving (Encryption)
```
PasswordDatabase object
    ↓
JSON serialization (Newtonsoft.Json)
    ↓
AES encryption (EncryptionService)
    ↓
Base64 encoding
    ↓
File write to disk
```

#### Loading (Decryption)
```
File read from disk
    ↓
Base64 decoding
    ↓
AES decryption (EncryptionService)
    ↓
JSON deserialization
    ↓
PasswordDatabase object
```

### Security Considerations

1. **Key Derivation**:
   - SHA256 is used for key derivation (256-bit key)
   - Master password strength directly impacts security
   - No salt used (consider adding in future versions)

2. **IV (Initialization Vector)**:
   - Currently uses MD5 hash of password
   - Should be random and stored with ciphertext in production
   - Current implementation acceptable for single-user use

3. **Master Password**:
   - Never stored locally
   - Used only during session initialization
   - Required to verify database integrity

## Building and Running

### Prerequisites
- .NET 10 SDK or Runtime
- Windows 10 or later

### Build
```bash
cd Cupcake
dotnet build
```

### Run
```bash
dotnet run
```

### Create Release Build
```bash
dotnet publish -c Release -o ./publish
```

Executable location: `publish\Cupcake.exe`

## NuGet Dependencies

- **Newtonsoft.Json 13.0.4**: JSON serialization/deserialization
- **System.Security.Cryptography.ProtectedData 11.0.0**: Cryptographic operations

## Usage Scenarios

### First-Time User
1. Launch application
2. Enter master password (creates new database)
3. Click Login
4. Add password entries via "Add Entry" button

### Existing User
1. Launch application
2. Enter master password
3. Click Login
4. Database loads from encrypted file
5. All entries displayed in list view

### Changing Database Location
1. Click File → Settings
2. Click Browse
3. Select new location
4. Click OK
5. Future saves will use new location

## Testing

### Demo Class
The `DatabaseServiceDemo` class demonstrates:
- Creating database service
- Adding entries
- Saving encrypted database
- Loading decrypted database
- Testing wrong password
- Adding new entries
- Persistence verification

To run demo code:
```csharp
DatabaseServiceDemo.Demo();
```

## Common Tasks

### Add Password Programmatically
```csharp
var dbService = new DatabaseService();
dbService.Initialize("masterPassword");
var db = dbService.LoadDatabase();

var entry = new PasswordEntry
{
    Name = "Gmail",
    Username = "user@gmail.com",
    Email = "user@gmail.com",
    Password = "SecurePass123!",
    Notes = "Main email account"
};

db.Entries.Add(entry);
dbService.SaveDatabase(db);
```

### Verify Password
```csharp
var dbService = new DatabaseService();
dbService.Initialize(userPassword);
try
{
    var db = dbService.LoadDatabase();
    // Password is correct
}
catch (InvalidOperationException)
{
    // Wrong password
}
```

## Limitations and Future Improvements

### Current Limitations
1. Single master password (no multi-user support)
2. No password strength indicator
3. No auto-lock timer
4. No search/filter functionality
5. Master password cannot be changed
6. No automatic backups
7. No export functionality

### Planned Enhancements
1. Password strength indicator
2. Password generator
3. Master password change capability
4. Auto-lock after inactivity
5. Search and filter
6. Import/Export (CSV, encrypted backup)
7. Categories/Tags for entries
8. Dark theme
9. Multi-language support
10. Cloud synchronization (encrypted)

## Security Best Practices for Users

1. **Strong Master Password**:
   - Minimum 12 characters
   - Mix of uppercase, lowercase, numbers, special characters
   - Avoid dictionary words

2. **Database Location**:
   - Store in secure location
   - Consider cloud backup (file is encrypted)
   - Don't share with others

3. **Master Password**:
   - Never share or write down
   - Don't use in email or messaging
   - Memorize or use secure password manager

4. **Regular Backups**:
   - Backup encrypted database file
   - Store backups securely
   - Test restore process

## Troubleshooting

### "Invalid Master Password" Error
- Verify correct master password
- Database file may be corrupted
- Try using backup if available

### Database Not Saving
- Check disk space
- Verify file location is writable
- Check Windows permissions

### Application Won't Start
- Verify .NET 10 installed: `dotnet --version`
- Check Windows version (Windows 10+)
- Review application logs

## Code Quality

### Design Patterns Used
1. **Service Pattern**: DatabaseService encapsulates data access
2. **Model Pattern**: Clear data models for entries and database
3. **Dialog Pattern**: Forms use ShowDialog for user interaction
4. **MVC-like**: Separation of UI and business logic

### Best Practices Implemented
1. Exception handling for encryption/decryption
2. Null checking and validation
3. Resource disposal (using statements)
4. Clear method naming conventions
5. Comments for complex logic

## Contributing Guidelines

1. Maintain code style consistency
2. Add comments for complex logic
3. Test thoroughly before submitting changes
4. Update documentation for new features
5. Follow security best practices

## License and Security Disclaimer

This project is provided as-is for educational and personal use. While it implements industry-standard encryption, it should not be used for highly sensitive passwords. Consider using established password managers (Bitwarden, 1Password, KeePass) for critical credentials.

---

**Last Updated**: November 30, 2026
**Version**: 1.0.0
**.NET Version**: 10.0
