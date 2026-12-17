namespace ResponsiJuniorProject;

internal sealed class DatabasePasswordDialog : Form
{
    private readonly TextBox _password = new() { UseSystemPasswordChar = true, Dock = DockStyle.Fill };

    public string Password => _password.Text;

    public DatabasePasswordDialog()
    {
        Text = "Koneksi PostgreSQL";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(450, 155);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 1,
            RowCount = 4
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 33));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(new Label { Text = "Password PostgreSQL (user postgres):", AutoSize = true }, 0, 0);
        layout.Controls.Add(_password, 0, 1);
        layout.Controls.Add(new Label
        {
            Text = "Disimpan terenkripsi untuk akun Windows ini.",
            AutoSize = true
        }, 0, 2);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var connect = new Button
        {
            Text = "Hubungkan",
            DialogResult = DialogResult.OK,
            AutoSize = true,
            Enabled = false
        };
        _password.TextChanged += (_, _) => connect.Enabled = _password.TextLength > 0;
        var cancel = new Button { Text = "Batal", DialogResult = DialogResult.Cancel, AutoSize = true };
        buttons.Controls.Add(connect);
        buttons.Controls.Add(cancel);
        layout.Controls.Add(buttons, 0, 3);
        Controls.Add(layout);

        AcceptButton = connect;
        CancelButton = cancel;
        ActiveControl = _password;
    }
}
