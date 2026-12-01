using Cupcake.Services;

namespace Cupcake;

public partial class LoginForm : Form
{
    private readonly DatabaseService _databaseService;
    private string? _masterPassword;

    public LoginForm(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
        this.Text = "Cupcake - Password Manager Login";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Size = new Size(400, 250);
    }

    public string? GetMasterPassword()
    {
        return _masterPassword;
    }

    private void LoginForm_Load(object sender, EventArgs e)
    {
        var labelTitle = new Label
        {
            Text = "Cupcake Password Manager",
            Font = new Font("Arial", 14, FontStyle.Bold),
            Location = new Point(50, 20),
            Size = new Size(300, 30),
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(labelTitle);

        var labelPassword = new Label
        {
            Text = "Master Password:",
            Location = new Point(30, 70),
            Size = new Size(100, 25),
            TextAlign = ContentAlignment.MiddleLeft
        };
        this.Controls.Add(labelPassword);

        var textBoxPassword = new TextBox
        {
            PasswordChar = '*',
            Location = new Point(30, 100),
            Size = new Size(340, 30),
            Name = "textBoxPassword"
        };
        this.Controls.Add(textBoxPassword);

        var buttonLogin = new Button
        {
            Text = "Login",
            Location = new Point(150, 150),
            Size = new Size(100, 40),
            Name = "buttonLogin"
        };
        buttonLogin.Click += (s, e) => LoginButton_Click(textBoxPassword);
        this.Controls.Add(buttonLogin);

        textBoxPassword.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Return)
            {
                e.Handled = true;
                LoginButton_Click(textBoxPassword);
            }
        };

        var labelInfo = new Label
        {
            Text = "Enter your master password to access stored passwords",
            Location = new Point(30, 200),
            Size = new Size(340, 30),
            Font = new Font("Arial", 9),
            ForeColor = Color.Gray,
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(labelInfo);

        textBoxPassword.Focus();
    }

    private void LoginButton_Click(TextBox passwordBox)
    {
        if (string.IsNullOrEmpty(passwordBox.Text))
        {
            MessageBox.Show("Please enter a master password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _masterPassword = passwordBox.Text;
            _databaseService.Initialize(_masterPassword);
            
            // Try to load the database to verify password
            _databaseService.LoadDatabase();
            
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Failed to unlock database. Please check your master password.\n\nError: " + ex.Message,
                "Authentication Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
            passwordBox.Clear();
            passwordBox.Focus();
        }
    }
}
