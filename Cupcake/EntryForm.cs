using Cupcake.Models;

namespace Cupcake;

public partial class EntryForm : Form
{
    private PasswordEntry? _entry;
    private bool _isNewEntry;

    public EntryForm(PasswordEntry? entry)
    {
        InitializeComponent();
        _entry = entry;
        _isNewEntry = entry == null;
        this.Text = _isNewEntry ? "Add New Password Entry" : "Edit Password Entry";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Size = new Size(500, 550);
        this.AutoScaleMode = AutoScaleMode.Font;
    }

    private void EntryForm_Load(object sender, EventArgs e)
    {
        int yPosition = 15;
        const int labelHeight = 20;
        const int controlHeight = 25;
        const int spacing = 5;
        const int labelWidth = 90;
        const int controlWidth = 350;
        const int xStart = 20;
        const int buttonSize = 25;

        // Name
        var labelName = new Label { Text = "Name:", Location = new Point(xStart, yPosition), Size = new Size(labelWidth, labelHeight), TextAlign = ContentAlignment.MiddleLeft };
        this.Controls.Add(labelName);
        yPosition += labelHeight;

        var textBoxName = new TextBox { Name = "textBoxName", Location = new Point(xStart, yPosition), Size = new Size(controlWidth, controlHeight) };
        if (_entry != null) textBoxName.Text = _entry.Name;
        this.Controls.Add(textBoxName);
        yPosition += controlHeight + spacing;

        // Username
        var labelUsername = new Label { Text = "Username:", Location = new Point(xStart, yPosition), Size = new Size(labelWidth, labelHeight), TextAlign = ContentAlignment.MiddleLeft };
        this.Controls.Add(labelUsername);
        yPosition += labelHeight;

        var textBoxUsername = new TextBox { Name = "textBoxUsername", Location = new Point(xStart + buttonSize + 5, yPosition), Size = new Size(controlWidth - buttonSize - 5, controlHeight) };
        if (_entry != null) textBoxUsername.Text = _entry.Username;

        var buttonCopyUsername = new Button
        {
            Text = "📋",
            Location = new Point(xStart, yPosition),
            Size = new Size(buttonSize, controlHeight),
            Font = new Font("Arial", 10)
        };
        buttonCopyUsername.Click += (s, e) => CopyToClipboard(textBoxUsername, "Username");
        this.Controls.Add(buttonCopyUsername);
        this.Controls.Add(textBoxUsername);
        yPosition += controlHeight + spacing;

        // Email
        var labelEmail = new Label { Text = "Email:", Location = new Point(xStart, yPosition), Size = new Size(labelWidth, labelHeight), TextAlign = ContentAlignment.MiddleLeft };
        this.Controls.Add(labelEmail);
        yPosition += labelHeight;

        var textBoxEmail = new TextBox { Name = "textBoxEmail", Location = new Point(xStart + buttonSize + 5, yPosition), Size = new Size(controlWidth - buttonSize - 5, controlHeight) };
        if (_entry != null) textBoxEmail.Text = _entry.Email;

        var buttonCopyEmail = new Button
        {
            Text = "📋",
            Location = new Point(xStart, yPosition),
            Size = new Size(buttonSize, controlHeight),
            Font = new Font("Arial", 10)
        };
        buttonCopyEmail.Click += (s, e) => CopyToClipboard(textBoxEmail, "Email");
        this.Controls.Add(buttonCopyEmail);
        this.Controls.Add(textBoxEmail);
        yPosition += controlHeight + spacing;

        // Password
        var labelPassword = new Label { Text = "Password:", Location = new Point(xStart, yPosition), Size = new Size(labelWidth, labelHeight), TextAlign = ContentAlignment.MiddleLeft };
        this.Controls.Add(labelPassword);
        yPosition += labelHeight;

        var textBoxPassword = new TextBox 
        { 
            Name = "textBoxPassword", 
            Location = new Point(xStart + buttonSize + 5, yPosition), 
            Size = new Size(controlWidth - buttonSize - 50, controlHeight),
            PasswordChar = '*'
        };
        if (_entry != null) textBoxPassword.Text = _entry.Password;

        var buttonCopyPassword = new Button
        {
            Text = "📋",
            Location = new Point(xStart, yPosition),
            Size = new Size(buttonSize, controlHeight),
            Font = new Font("Arial", 10)
        };
        buttonCopyPassword.Click += (s, e) => CopyToClipboard(textBoxPassword, "Password");
        this.Controls.Add(buttonCopyPassword);
        this.Controls.Add(textBoxPassword);

        var showPasswordCheckBox = new CheckBox 
        { 
            Text = "Show", 
            Location = new Point(xStart + controlWidth - 90, yPosition), 
            Size = new Size(45, controlHeight),
            TextAlign = ContentAlignment.MiddleCenter
        };
        showPasswordCheckBox.CheckedChanged += (s, e) =>
        {
            textBoxPassword.PasswordChar = showPasswordCheckBox.Checked ? '\0' : '*';
        };
        this.Controls.Add(showPasswordCheckBox);
        yPosition += controlHeight + spacing;

        // Notes
        var labelNotes = new Label { Text = "Notes:", Location = new Point(xStart, yPosition), Size = new Size(labelWidth, labelHeight), TextAlign = ContentAlignment.MiddleLeft };
        this.Controls.Add(labelNotes);
        yPosition += labelHeight;

        var textBoxNotes = new TextBox 
        { 
            Name = "textBoxNotes", 
            Location = new Point(xStart, yPosition), 
            Size = new Size(controlWidth, 70),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical
        };
        if (_entry != null) textBoxNotes.Text = _entry.Notes;
        this.Controls.Add(textBoxNotes);
        yPosition += 70 + spacing;

        // Buttons - positioned at calculated yPosition with better spacing
        var buttonSave = new Button
        {
            Text = "Save",
            Location = new Point(150, yPosition),
            Size = new Size(100, 35)
        };
        buttonSave.Click += (s, e) => SaveButton_Click(textBoxName, textBoxUsername, textBoxEmail, textBoxPassword, textBoxNotes);
        this.Controls.Add(buttonSave);

        var buttonCancel = new Button
        {
            Text = "Cancel",
            Location = new Point(260, yPosition),
            Size = new Size(100, 35),
            DialogResult = DialogResult.Cancel
        };
        this.Controls.Add(buttonCancel);

        this.CancelButton = buttonCancel;
        textBoxName.Focus();
    }

    private void CopyToClipboard(TextBox textBox, string fieldName)
    {
        if (string.IsNullOrEmpty(textBox.Text))
        {
            MessageBox.Show($"The {fieldName} field is empty.", "Nothing to Copy", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            Clipboard.SetText(textBox.Text);
            MessageBox.Show($"{fieldName} copied to clipboard!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to copy {fieldName} to clipboard.\n\nError: {ex.Message}", "Copy Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveButton_Click(TextBox textBoxName, TextBox textBoxUsername, TextBox textBoxEmail, TextBox textBoxPassword, TextBox textBoxNotes)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(textBoxName.Text))
        {
            MessageBox.Show("Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            textBoxName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(textBoxPassword.Text))
        {
            MessageBox.Show("Password is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            textBoxPassword.Focus();
            return;
        }

        // Update or create entry
        if (_entry == null)
        {
            _entry = new PasswordEntry();
        }

        _entry.Name = textBoxName.Text;
        _entry.Username = textBoxUsername.Text;
        _entry.Email = textBoxEmail.Text;
        _entry.Password = textBoxPassword.Text;
        _entry.Notes = textBoxNotes.Text;
        _entry.UpdatedAt = DateTime.Now;

        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    public PasswordEntry GetEntry()
    {
        return _entry ?? new PasswordEntry();
    }
}

