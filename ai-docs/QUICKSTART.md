# Cupcake Password Manager - Quick Start Guide

## Installation & First Run

### Step 1: Verify .NET 10 Installation
Open PowerShell and check if .NET is installed:
```powershell
dotnet --version
```
Should show version 11.0.xxx or later (SDK for .NET 10 or higher).

### Step 2: Navigate to Project
```powershell
cd <project-root>\Cupcake
```

### Step 3: Build the Project
```powershell
dotnet build
```

### Step 4: Run the Application
```powershell
dotnet run
```

## First Time Setup

1. **Login Screen Appears**
   - Enter a strong master password (at least 12 characters)
   - Mix uppercase, lowercase, numbers, and special characters
   - Example: `MyP@ssw0rd!2024`

2. **Create Database**
   - Click the "Login" button
   - Application creates encrypted database in: `%APPDATA%\Cupcake\cupcake.json.enc`
   - Main window opens showing empty password list

## Adding Your First Password Entry

1. Click **"Add Entry"** button in the toolbar
2. Fill in the fields:
   - **Name**: "Gmail" (what you'll call this account)
   - **Username**: "john.doe" (your Gmail username or email)
   - **Email**: "john.doe@gmail.com" (email address)
   - **Password**: "YourGmailPassword" (actual password)
   - **Notes**: "Main email account" (optional)
3. Check the **"Show"** checkbox to verify the password
4. Click **"Save"**
5. Entry appears in the main list

## Daily Usage

### Opening the Application
```powershell
cd <project-root>\Cupcake
dotnet run
```

### Accessing Your Passwords
1. Enter your master password
2. Click "Login"
3. All your stored entries appear in the list

### Finding a Specific Entry
Scroll through the list to find the entry you need. Future versions will include search.

### Copying a Password
1. Select the entry you want
2. Click "Edit Entry" or double-click
3. The password field shows as masked (`*****`)
4. Check "Show" to see the actual password
5. Copy the password manually

### Editing an Entry
1. Select the entry from the list
2. Click "Edit Entry" (or double-click)
3. Modify the fields
4. Click "Save"

### Deleting an Entry
1. Select the entry
2. Click "Delete Entry"
3. Confirm deletion
4. Entry is removed from database

## Customizing Database Location

If you want to store the encrypted database in a different location:

1. Click **File → Settings**
2. Click the **"Browse..."** button
3. Choose a new location (e.g., cloud storage folder)
4. Click **"OK"**
5. Database is saved at new location from now on

**Note**: The file is encrypted, so storing in cloud is safe.

## Safety Tips

### Master Password Guidelines
- ✓ Use at least 12 characters
- ✓ Mix uppercase (A-Z), lowercase (a-z), numbers (0-9), special (!@#$)
- ✓ Avoid your name or birthday
- ✓ Avoid common words or patterns
- ✓ Make it unique (not used elsewhere)

### Good Example
```
Tr0pic@lSunset#2024!Blue
```

### Backup Your Database
1. Navigate to database location: `%APPDATA%\Cupcake\`
2. Copy `cupcake.json.enc` to a secure location
3. Store backup in cloud storage or external drive
4. Test recovery regularly

### Never Forget Your Master Password
- Once set, it cannot be changed (current version)
- Forgotten password = lost access
- Write it down in a secure location separate from computer
- Or memorize it

## Common Tasks

### Export Passwords (Manual)
Currently not built-in, but you can:
1. Edit Entry on each password
2. Note down the password details
3. Store in another application

### Create a Portable Version
If you want to use on multiple computers:
1. Build a Release version: `dotnet publish -c Release`
2. Copy `Cupcake.exe` and dependencies from `publish` folder
3. Run on another Windows machine (requires .NET 10 runtime)
4. Use same master password
5. Set database location to shared folder or USB drive

### Reset Everything
If you want to start fresh:
1. Close the application
2. Delete the database file: `%APPDATA%\Cupcake\cupcake.json.enc`
3. Restart application
4. Enter a new master password

## Troubleshooting

### "Invalid Master Password" Error
**Problem**: Can't log in
**Solution**: 
- Verify you're typing the correct master password
- Check CAPS LOCK is off
- If using non-English keyboard, switch to English
- Database file might be corrupted (check backup)

### Application Won't Start
**Problem**: Application crashes on launch
**Solution**:
- Verify .NET 10 installed: `dotnet --version`
- Run from PowerShell to see error messages
- Check Windows version (Windows 10 or later)

### Can't Find Database File
**Problem**: "File not found" error
**Solution**:
- Default location: `C:\Users\YourUsername\AppData\Roaming\Cupcake\`
- Paste path in Windows Explorer address bar: `%APPDATA%\Cupcake\`
- If using custom location, check Settings

### Database File Corrupt
**Problem**: Can't load database
**Solution**:
- Restore from backup if available
- If no backup, data is lost
- Always maintain current backup

## Keyboard Shortcuts

Currently available:
- **Alt+F**: File menu
- **Tab**: Navigate between fields
- **Enter**: Save/Submit (in dialogs)
- **Esc**: Cancel/Close dialog

## Advanced Usage

### Running from Command Line
```powershell
# Run directly with dotnet
dotnet run

# Run with specific arguments (future versions)
dotnet run -- --database "C:\MyPasswords\data.json.enc"

# Run release build
.\bin\Release\net10.0-windows\Cupcake.exe
```

### Understanding Encryption
Your passwords are encrypted using:
- **Algorithm**: AES-256 (military-grade)
- **Master Password**: Used as key
- **Storage**: Base64-encoded in JSON file
- **Strength**: Strong as your master password

## Getting Help

### Check Application Logs
When running from command line, error messages appear in the terminal.

### Manual Database Recovery
If database is corrupted:
1. The `.json.enc` file is encrypted
2. Without the original master password, it cannot be recovered
3. Always maintain backups

### Reinstall Application
```powershell
cd <project-root>
git clean -fd  # Remove old build files
dotnet build
dotnet run
```

## Next Steps

After initial setup:
1. Add all your important passwords
2. Create a database backup
3. Test recovery process
4. Customize database location if desired
5. Set a strong master password you won't forget

## Important Reminders

⚠️ **Master Password is Critical**
- Once set, it cannot be changed
- Forgotten = data inaccessible
- Choose carefully and remember it

⚠️ **Keep Backups**
- Regular backups prevent data loss
- Store backups separately and securely

⚠️ **Security First**
- Use strong master password
- Don't share with anyone
- Run on secure computer

---

**Version**: 1.0.0
**Last Updated**: November 30, 2026

Need more help? Check DEVELOPER_GUIDE.md or README.md
