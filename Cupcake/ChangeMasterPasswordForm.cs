using Cupcake.Models;
using Cupcake.Services;

namespace Cupcake;

public class ChangeMasterPasswordForm : Form
{
    private readonly DatabaseService _databaseService;
    private readonly PasswordDatabase _database;
    private readonly TextBox _currentPassword = new TextBox { UseSystemPasswordChar = true };
    private readonly TextBox _newPassword = new TextBox { UseSystemPasswordChar = true };
    private readonly TextBox _confirmPassword = new TextBox { UseSystemPasswordChar = true };

    public ChangeMasterPasswordForm(DatabaseService databaseService, PasswordDatabase database)
    {
        _databaseService = databaseService;
        _database = database;
        Text = "Change Master Password";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(400, 245);

        Controls.Add(new Label { Text = "Current master password:", Location = new Point(20, 20), AutoSize = true });
        _currentPassword.Location = new Point(20, 42);
        _currentPassword.Width = 360;
        Controls.Add(_currentPassword);

        Controls.Add(new Label { Text = "New master password:", Location = new Point(20, 75), AutoSize = true });
        _newPassword.Location = new Point(20, 97);
        _newPassword.Width = 360;
        Controls.Add(_newPassword);

        Controls.Add(new Label { Text = "Confirm new master password:", Location = new Point(20, 130), AutoSize = true });
        _confirmPassword.Location = new Point(20, 152);
        _confirmPassword.Width = 360;
        Controls.Add(_confirmPassword);

        var changeButton = new Button { Text = "Change", Location = new Point(215, 195), Size = new Size(80, 30) };
        changeButton.Click += ChangeButton_Click;
        Controls.Add(changeButton);
        var cancelButton = new Button { Text = "Cancel", Location = new Point(300, 195), Size = new Size(80, 30), DialogResult = DialogResult.Cancel };
        Controls.Add(cancelButton);
        AcceptButton = changeButton;
        CancelButton = cancelButton;
    }

    private void ChangeButton_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_currentPassword.Text) || string.IsNullOrEmpty(_newPassword.Text))
        {
            MessageBox.Show("Enter the current and new master passwords.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_newPassword.Text != _confirmPassword.Text)
        {
            MessageBox.Show("The new master passwords do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _confirmPassword.Focus();
            return;
        }

        try
        {
            _databaseService.ChangeMasterPassword(_currentPassword.Text, _newPassword.Text, _database);
            MessageBox.Show("Master password changed successfully.", "Master Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to change master password: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
