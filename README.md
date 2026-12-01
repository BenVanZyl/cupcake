# Cupcake - Password Manager

A secure, user-friendly Windows password manager application built with .NET 10 and Windows Forms. All passwords are encrypted and stored in a JSON file with customizable location.

## Features

- **Secure Encryption**: Uses AES encryption with SHA256 key derivation
- **Master Password Protection**: Access entire password database with a single master password
- **Master Password Change**: Re-encrypt the database with a new master password
- **Password Entry Management**: Store Name, Username, Email, Password, and Notes for each entry
- **Customizable Database Location**: Choose where to store your encrypted password database
- **User-Friendly Interface**: Intuitive Windows Forms UI for easy management
- **Full CRUD Operations**: Add, view, edit, and delete password entries
- **Search**: Filter the password list by any displayed column
- **Encrypted Storage**: All data is encrypted using AES-256 before being saved to disk

## System Requirements

- Windows 10 or later
- .NET 10 Runtime or SDK

## Installation

1. Clone or download the Cupcake repository
2. Navigate to the project directory:
   ```
   cd Cupcake\Cupcake
   ```
3. Build the application:
   ```
   dotnet build
   ```

## Running the Application

```bash
cd Cupcake\Cupcake
dotnet run
```

Or build and run the executable directly:
```bash
dotnet build --configuration Release
# Navigate to bin\Release\net10.0-windows and run Cupcake.exe
```

## Usage

### First Time Setup

1. Launch the application
2. Enter a **strong master password** when prompted
3. Click "Login"
4. The application will create an encrypted database file

### Adding a Password Entry

1. Click the "Add Entry" button in the toolbar
2. Fill in the following fields:
   - **Name**: A descriptive name for the account (e.g., "Gmail", "Twitter")
   - **Username**: The username or login ID
   - **Email**: Associated email address (optional)
   - **Password**: The password to store
   - **Notes**: Any additional notes or hints (optional)
3. Check "Show" to verify the password before saving
4. Click "Save"

### Editing a Password Entry

1. Select an entry from the list
2. Click "Edit Entry" or double-click the entry
3. Modify the desired fields
4. Click "Save"

### Deleting a Password Entry

1. Select an entry from the list
2. Click "Delete Entry"
3. Confirm the deletion

### Searching Password Entries

Type in the toolbar's Search box to filter the list as you type. Search matches
the displayed name, username, email, created date, and modified date without
regard to case. Clear the box to show all entries.

### Changing the Master Password

Select File → Change Master Password, enter the current password and the new
password twice, then click Change. The current database is re-encrypted with
the new password. Existing backups retain their original password.

### Customizing Database Location

1. Click File → Settings
2. Click "Browse..."
3. Select a new location for your encrypted database file
4. Click "OK"

## Security Features

### Encryption Details

- **Algorithm**: AES (Advanced Encryption Standard)
- **Key Derivation**: SHA256 hash of master password
- **IV (Initialization Vector)**: MD5 hash of master password
- **Storage Format**: Base64 encoded encrypted JSON

### Best Practices

1. **Use a Strong Master Password**: Create a password with:
   - At least 12 characters
   - Mix of uppercase and lowercase letters
   - Numbers and special characters
   - Avoid dictionary words or personal information

2. **Keep Your Database Secure**:
   - Store the encrypted file (.json.enc) in a safe location
   - Consider storing it in cloud backup services (the file is encrypted, so it's safe)
   - Don't share your master password

3. **Regular Backups**:
   - Regularly backup your encrypted database file
   - Store backups in a secure location

## Project Structure

```
Cupcake/
├── Program.cs                 # Application entry point
├── Form1.cs                   # Main password manager UI
├── LoginForm.cs               # Master password login form
├── EntryForm.cs               # Password entry add/edit form
├── SettingsForm.cs            # Application settings
├── Models/
│   ├── PasswordEntry.cs       # Password entry data model
│   └── PasswordDatabase.cs    # Database collection model
└── Services/
    └── DatabaseService.cs     # Encryption and database management
```

## Data Model

Each password entry stores:

```json
{
  "Id": "unique-identifier",
  "Name": "Account Name",
  "Username": "user@example.com",
  "Email": "user@example.com",
  "Password": "encrypted-password",
  "Notes": "Any additional notes",
  "CreatedAt": "2026-11-30T10:25:00",
  "UpdatedAt": "2026-11-30T10:25:00"
}
```

## Encrypted Database Format

The database is stored as an encrypted JSON file with the `.json.enc` extension:

1. The PasswordDatabase object is serialized to JSON
2. The JSON is encrypted using AES-256 with:
   - Key: SHA256(master_password)
   - IV: MD5(master_password)
3. The encrypted bytes are Base64 encoded
4. The encoded string is saved to the file

## Troubleshooting

### "Invalid Master Password" Error

This occurs when:
- You entered an incorrect master password on subsequent logins
- The database file is corrupted

**Solution**: Ensure you're using the correct master password. If you've forgotten it, the database cannot be recovered.

### Database File Not Found

If the application can't find the database file:
- It will create a new one on the first save
- Use Settings to verify or change the database location

### Application Won't Start

Ensure you have:
- .NET 10 installed
- Windows 10 or later
- Sufficient disk space for the database file

## Limitations

- No automatic backups
- Single user per database (no multi-user support)
- No auto-lock feature (relies on Windows lock)

## Future Enhancements

Potential features for future versions:
- Password generation tool
- Auto-lock after inactivity
- Password strength indicator
- Export/Import capabilities
- Cloud synchronization
- Multi-language support

## License

This project is provided as-is for personal use.

## Security Disclaimer

While this application implements industry-standard encryption, no security system is 100% foolproof. For sensitive passwords, consider using established password managers like Bitwarden, 1Password, or KeePass. This application is designed as an educational tool and for personal use with less critical passwords.

---

**Developed with .NET 10 and Windows Forms**
