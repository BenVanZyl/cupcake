using Cupcake.Services;

namespace Cupcake;

public partial class SettingsForm : Form
{
    private readonly DatabaseService _databaseService;

    public SettingsForm(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
        this.Text = "Settings";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Size = new Size(600, 300);
    }

    private void SettingsForm_Load(object sender, EventArgs e)
    {
        var labelTitle = new Label
        {
            Text = "Settings",
            Font = new Font("Arial", 14, FontStyle.Bold),
            Location = new Point(20, 20),
            Size = new Size(560, 30),
            TextAlign = ContentAlignment.MiddleLeft
        };
        this.Controls.Add(labelTitle);

        var labelDatabasePath = new Label
        {
            Text = "Database File Location:",
            Location = new Point(20, 70),
            Size = new Size(200, 25),
            TextAlign = ContentAlignment.MiddleLeft
        };
        this.Controls.Add(labelDatabasePath);

        var textBoxPath = new TextBox
        {
            Name = "textBoxPath",
            Location = new Point(20, 100),
            Size = new Size(400, 30),
            Text = _databaseService.GetFilePath(),
            ReadOnly = true
        };
        this.Controls.Add(textBoxPath);

        var buttonBrowse = new Button
        {
            Text = "Browse...",
            Location = new Point(430, 100),
            Size = new Size(100, 30)
        };
        buttonBrowse.Click += (s, e) => BrowseButton_Click(textBoxPath);
        this.Controls.Add(buttonBrowse);

        var labelInfo = new Label
        {
            Text = "The database file will be encrypted and stored at the selected location.",
            Location = new Point(20, 140),
            Size = new Size(560, 40),
            Font = new Font("Arial", 9),
            ForeColor = Color.Gray,
            AutoSize = false
        };
        this.Controls.Add(labelInfo);

        var buttonOK = new Button
        {
            Text = "OK",
            Location = new Point(400, 230),
            Size = new Size(80, 35),
            DialogResult = DialogResult.OK
        };
        this.Controls.Add(buttonOK);
        this.CancelButton = buttonOK;
        this.AcceptButton = buttonOK;
    }

    private void BrowseButton_Click(TextBox textBoxPath)
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Encrypted JSON Files (*.json.enc)|*.json.enc|All Files (*.*)|*.*",
            DefaultExt = ".json.enc",
            FileName = "cupcake.json.enc"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _databaseService.SetFilePath(dialog.FileName);
            textBoxPath.Text = dialog.FileName;
        }
    }
}
