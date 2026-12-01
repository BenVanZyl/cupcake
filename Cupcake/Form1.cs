using Cupcake.Models;
using Cupcake.Services;

namespace Cupcake;

public partial class Form1 : Form
{
    private readonly DatabaseService _databaseService;
    private PasswordDatabase _database;
    private readonly ToolStripTextBox _searchBox = new ToolStripTextBox
    {
        AccessibleName = "Search password entries",
        ToolTipText = "Filter the displayed columns",
        AutoSize = false,
        Width = 200
    };

    public Form1()
    {
        InitializeComponent();
        _databaseService = new DatabaseService();
        _database = new PasswordDatabase();
        this.Text = "Cupcake - Password Manager";
        this.Size = new Size(1000, 600);
        this.StartPosition = FormStartPosition.CenterScreen;
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        // Show login form
        var loginForm = new LoginForm(_databaseService);
        if (loginForm.ShowDialog(this) != DialogResult.OK)
        {
            this.Close();
            return;
        }

        // Load the database
        try
        {
            _database = _databaseService.LoadDatabase();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to load database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            this.Close();
            return;
        }

        InitializeUI();
        LoadPasswordsIntoListView();
    }

    private void InitializeUI()
    {
        // Create menu strip
        var menuStrip = new MenuStrip();
        
        var fileMenu = new ToolStripMenuItem("File");
        var settingsMenuItem = new ToolStripMenuItem("Settings");
        settingsMenuItem.Click += Settings_Click;
        fileMenu.DropDownItems.Add(settingsMenuItem);
        var changePasswordMenuItem = new ToolStripMenuItem("Change Master Password...");
        changePasswordMenuItem.Click += ChangeMasterPassword_Click;
        fileMenu.DropDownItems.Add(changePasswordMenuItem);
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        var exitMenuItem = new ToolStripMenuItem("Exit");
        exitMenuItem.Click += (s, e) => this.Close();
        fileMenu.DropDownItems.Add(exitMenuItem);
        menuStrip.Items.Add(fileMenu);

        this.MainMenuStrip = menuStrip;
        this.Controls.Add(menuStrip);

        // Create toolbar
        var toolStrip = new ToolStrip();
        var addButton = new ToolStripButton("Add Entry");
        addButton.Click += AddEntry_Click;
        toolStrip.Items.Add(addButton);

        var editButton = new ToolStripButton("Edit Entry");
        editButton.Click += EditEntry_Click;
        toolStrip.Items.Add(editButton);

        var deleteButton = new ToolStripButton("Delete Entry");
        deleteButton.Click += DeleteEntry_Click;
        toolStrip.Items.Add(deleteButton);

        toolStrip.Items.Add(new ToolStripSeparator());

        var refreshButton = new ToolStripButton("Refresh");
        refreshButton.Click += (s, e) => LoadPasswordsIntoListView();
        toolStrip.Items.Add(refreshButton);

        toolStrip.Items.Add(new ToolStripSeparator());
        toolStrip.Items.Add(new ToolStripLabel("Search:"));
        _searchBox.TextChanged += (s, e) => LoadPasswordsIntoListView();
        toolStrip.Items.Add(_searchBox);

        this.Controls.Add(toolStrip);

        // Create list view
        var listView = new ListView
        {
            Name = "listViewPasswords",
            Location = new Point(10, 50),
            Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 110),
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
        };

        listView.Columns.Add("Name", 150);
        listView.Columns.Add("Username", 150);
        listView.Columns.Add("Email", 150);
        listView.Columns.Add("Created", 120);
        listView.Columns.Add("Modified", 120);

        listView.DoubleClick += (s, e) => EditEntry_Click(null, null);
        
        // Add context menu for copy operations
        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.Add("Copy Username", null, (s, e) => CopyFromListView(listView, 1)); // Column 1 is Username
        contextMenu.Items.Add("Copy Email", null, (s, e) => CopyFromListView(listView, 2));     // Column 2 is Email
        contextMenu.Items.Add("Copy Password", null, (s, e) => CopyPasswordFromListView(listView)); // Password not in list
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add("View/Edit Entry", null, (s, e) => EditEntry_Click(null, null));
        listView.ContextMenuStrip = contextMenu;
        
        this.Controls.Add(listView);

        // Create status bar
        var statusStrip = new StatusStrip();
        statusStrip.Items.Add(new ToolStripStatusLabel("Ready"));
        this.Controls.Add(statusStrip);
    }

    private void LoadPasswordsIntoListView()
    {
        var listView = this.Controls["listViewPasswords"] as ListView;
        if (listView == null) return;

        var searchText = _searchBox.Text.Trim();
        listView.Items.Clear();

        foreach (var entry in _database.Entries)
        {
            var item = new ListViewItem(entry.Name)
            {
                Tag = entry.Id
            };
            item.SubItems.Add(entry.Username);
            item.SubItems.Add(entry.Email);
            item.SubItems.Add(entry.CreatedAt.ToString("yyyy-MM-dd HH:mm"));
            item.SubItems.Add(entry.UpdatedAt.ToString("yyyy-MM-dd HH:mm"));

            if (searchText.Length == 0 || item.SubItems.Cast<ListViewItem.ListViewSubItem>()
                .Any(subItem => subItem.Text.Contains(searchText, StringComparison.OrdinalIgnoreCase)))
            {
                listView.Items.Add(item);
            }
        }

        UpdateStatus(searchText.Length == 0
            ? $"Total passwords: {_database.Entries.Count}"
            : $"Showing {listView.Items.Count} of {_database.Entries.Count} passwords");
    }

    private void AddEntry_Click(object? sender, EventArgs? e)
    {
        var entryForm = new EntryForm(null);
        if (entryForm.ShowDialog(this) == DialogResult.OK)
        {
            var entry = entryForm.GetEntry();
            _database.Entries.Add(entry);
            SaveDatabase();
            LoadPasswordsIntoListView();
        }
    }

    private void EditEntry_Click(object? sender, EventArgs? e)
    {
        var listView = this.Controls["listViewPasswords"] as ListView;
        if (listView == null || listView.SelectedItems.Count == 0)
        {
            MessageBox.Show("Please select an entry to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var selectedId = listView.SelectedItems[0].Tag as string;
        var entry = _database.Entries.FirstOrDefault(x => x.Id == selectedId);
        
        if (entry == null) return;

        var entryForm = new EntryForm(entry);
        if (entryForm.ShowDialog(this) == DialogResult.OK)
        {
            var updatedEntry = entryForm.GetEntry();
            var index = _database.Entries.IndexOf(entry);
            _database.Entries[index] = updatedEntry;
            SaveDatabase();
            LoadPasswordsIntoListView();
        }
    }

    private void DeleteEntry_Click(object? sender, EventArgs? e)
    {
        var listView = this.Controls["listViewPasswords"] as ListView;
        if (listView == null || listView.SelectedItems.Count == 0)
        {
            MessageBox.Show("Please select an entry to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var selectedId = listView.SelectedItems[0].Tag as string;
        var entryName = listView.SelectedItems[0].Text;

        if (MessageBox.Show(
            $"Are you sure you want to delete '{entryName}'?",
            "Confirm Deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _database.Entries.RemoveAll(x => x.Id == selectedId);
            SaveDatabase();
            LoadPasswordsIntoListView();
        }
    }

    private void Settings_Click(object? sender, EventArgs? e)
    {
        var settingsForm = new SettingsForm(_databaseService);
        settingsForm.ShowDialog(this);
    }

    private void ChangeMasterPassword_Click(object? sender, EventArgs? e)
    {
        using var form = new ChangeMasterPasswordForm(_databaseService, _database);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            UpdateStatus("Master password changed successfully");
        }
    }

    private void SaveDatabase()
    {
        try
        {
            _databaseService.SaveDatabase(_database);
            UpdateStatus("Database saved successfully");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to save database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateStatus(string message)
    {
        var statusStrip = this.Controls.OfType<StatusStrip>().FirstOrDefault();
        if (statusStrip != null && statusStrip.Items.Count > 0)
        {
            ((ToolStripStatusLabel)statusStrip.Items[0]).Text = message;
        }
    }

    private void CopyFromListView(ListView listView, int columnIndex)
    {
        if (listView.SelectedItems.Count == 0)
        {
            MessageBox.Show("Please select an entry first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var selectedItem = listView.SelectedItems[0];
        if (columnIndex >= selectedItem.SubItems.Count)
        {
            MessageBox.Show("Field not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var textToCopy = selectedItem.SubItems[columnIndex].Text;
        if (string.IsNullOrEmpty(textToCopy))
        {
            MessageBox.Show("This field is empty.", "Nothing to Copy", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            Clipboard.SetText(textToCopy);
            var fieldName = columnIndex == 1 ? "Username" : "Email";
            UpdateStatus($"{fieldName} copied to clipboard!");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to copy to clipboard.\n\nError: {ex.Message}", "Copy Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CopyPasswordFromListView(ListView listView)
    {
        if (listView.SelectedItems.Count == 0)
        {
            MessageBox.Show("Please select an entry first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var selectedId = listView.SelectedItems[0].Tag as string;
        var entry = _database.Entries.FirstOrDefault(x => x.Id == selectedId);

        if (entry == null)
        {
            MessageBox.Show("Entry not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrEmpty(entry.Password))
        {
            MessageBox.Show("This entry has no password.", "Nothing to Copy", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            Clipboard.SetText(entry.Password);
            UpdateStatus("Password copied to clipboard!");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to copy password to clipboard.\n\nError: {ex.Message}", "Copy Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.CloseReason == CloseReason.UserClosing)
        {
            var result = MessageBox.Show(
                "Are you sure you want to close the application?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
