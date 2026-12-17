using Npgsql;
using System.Globalization;
using System.Security.Cryptography;
using ResponsiJuniorProject.Data;
using ResponsiJuniorProject.Models;

namespace ResponsiJuniorProject
{
    public partial class Form1 : Form
    {
        private IRepository<Developer>? _developerRepository;
        private List<Developer> _developers = [];
        private Developer? _selectedDeveloper;
        private bool _busy;

        public Form1()
        {
            InitializeComponent();

            dgvPerformaTim.AutoGenerateColumns = false;
            var indonesia = CultureInfo.GetCultureInfo("id-ID");
            colSkor.DefaultCellStyle.Format = "0.##";
            colSkor.DefaultCellStyle.FormatProvider = indonesia;
            colTotalGaji.DefaultCellStyle.Format = "C0";
            colTotalGaji.DefaultCellStyle.FormatProvider = indonesia;
            dgvPerformaTim.SelectionChanged += DeveloperSelectionChanged;
            btnInsert.Click += InsertDeveloper;
            btnUpdate.Click += UpdateDeveloper;
            btnDelete.Click += DeleteDeveloper;
            Shown += ConnectToDatabase;
            SetBusy(false);
        }

        private async void ConnectToDatabase(object? sender, EventArgs e)
        {
            Shown -= ConnectToDatabase;
            SetBusy(true);

            try
            {
                string? configuredConnection = Environment.GetEnvironmentVariable("RESPONSI_DB_CONNECTION_STRING");
                var connection = string.IsNullOrWhiteSpace(configuredConnection)
                    ? new NpgsqlConnectionStringBuilder
                    {
                        Host = "127.0.0.1",
                        Port = 5432,
                        Database = "responsi_junior_project",
                        Username = "postgres",
                        Timeout = 5
                    }
                    : new NpgsqlConnectionStringBuilder(configuredConnection);

                bool useLocalPassword = string.IsNullOrWhiteSpace(configuredConnection);
                bool savePassword = false;
                if (useLocalPassword)
                {
                    connection.Password = LocalDatabasePassword.Read() ?? string.Empty;
                    savePassword = connection.Password.Length == 0;
                }

                while (true)
                {
                    if (savePassword)
                    {
                        using var dialog = new DatabasePasswordDialog();
                        if (dialog.ShowDialog(this) != DialogResult.OK)
                            return;

                        connection.Password = dialog.Password;
                    }

                    try
                    {
                        var projectRepository = new ProyekRepository(connection.ConnectionString);
                        var developerRepository = new DeveloperRepository(connection.ConnectionString);
                        var projects = await projectRepository.GetAllAsync();
                        var developers = await developerRepository.GetAllAsync();

                        cmbProyek.DisplayMember = nameof(Proyek.NamaProyek);
                        cmbProyek.ValueMember = nameof(Proyek.IdProyek);
                        cmbProyek.DataSource = projects;
                        _developerRepository = developerRepository;
                        ShowDevelopers(developers);

                        if (savePassword && connection.Password is string password)
                        {
                            try
                            {
                                LocalDatabasePassword.Save(password);
                            }
                            catch (Exception ex) when (
                                ex is IOException or UnauthorizedAccessException or CryptographicException)
                            {
                                MessageBox.Show(this,
                                    "Koneksi berhasil, tetapi password tidak bisa disimpan di akun Windows ini.",
                                    "Koneksi PostgreSQL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }

                        return;
                    }
                    catch (PostgresException ex) when (
                        useLocalPassword && ex.SqlState == PostgresErrorCodes.InvalidPassword)
                    {
                        savePassword = true;
                        MessageBox.Show(this, "Password PostgreSQL salah. Coba lagi.",
                            "Koneksi PostgreSQL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Gagal memuat data PostgreSQL", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void ShowDevelopers(List<Developer> developers)
        {
            _developers = developers;
            dgvPerformaTim.DataSource = _developers.Select(DeveloperTableRow.FromDeveloper).ToList();
            dgvPerformaTim.ClearSelection();
            dgvPerformaTim.CurrentCell = null;
            _selectedDeveloper = null;
            txtNamaDeveloper.Clear();
            cmbProyek.SelectedIndex = -1;
            cmbStatusKontrak.SelectedIndex = -1;
            numFiturSelesai.Value = 0;
            numJumlahBug.Value = 0;
        }

        private void DeveloperSelectionChanged(object? sender, EventArgs e)
        {
            if (_busy)
                return;

            var row = dgvPerformaTim.SelectedRows.Count > 0
                ? dgvPerformaTim.SelectedRows[0].DataBoundItem as DeveloperTableRow
                : null;
            _selectedDeveloper = row is null
                ? null
                : _developers.Find(developer => developer.IdDev == row.IdDev);

            if (_selectedDeveloper is Developer selected)
            {
                txtNamaDeveloper.Text = selected.NamaDev;
                cmbStatusKontrak.SelectedItem = selected.StatusKontrak;
                if (selected.IdProyek is int projectId)
                    cmbProyek.SelectedValue = projectId;
                else
                    cmbProyek.SelectedIndex = -1;

                numFiturSelesai.Value = selected.FiturSelesai;
                numJumlahBug.Value = selected.JumlahBug;
            }

            SetBusy(false);
        }

        private Developer? ReadDeveloperInput(int id)
        {
            if (string.IsNullOrWhiteSpace(txtNamaDeveloper.Text))
            {
                MessageBox.Show(this, "Nama developer harus diisi.", "Data Developer");
                txtNamaDeveloper.Focus();
                return null;
            }

            if (cmbStatusKontrak.SelectedItem is not string contract)
            {
                MessageBox.Show(this, "Pilih status kontrak.", "Data Developer");
                cmbStatusKontrak.Focus();
                return null;
            }

            var developer = Developer.Create(contract);
            developer.IdDev = id;
            developer.NamaDev = txtNamaDeveloper.Text;
            developer.IdProyek = cmbProyek.SelectedValue as int?;
            developer.FiturSelesai = (int)numFiturSelesai.Value;
            developer.JumlahBug = (int)numJumlahBug.Value;
            return developer;
        }

        private async void InsertDeveloper(object? sender, EventArgs e)
        {
            if (ReadDeveloperInput(0) is Developer developer)
                await ChangeDeveloperAsync(async repository => await repository.InsertAsync(developer) > 0);
        }

        private async void UpdateDeveloper(object? sender, EventArgs e)
        {
            if (_selectedDeveloper is Developer selected && ReadDeveloperInput(selected.IdDev) is Developer developer)
                await ChangeDeveloperAsync(repository => repository.UpdateAsync(developer));
        }

        private async void DeleteDeveloper(object? sender, EventArgs e)
        {
            if (_selectedDeveloper is not Developer selected)
                return;

            var result = MessageBox.Show(this, $"Hapus developer {selected.NamaDev}?", "Konfirmasi Hapus",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
                await ChangeDeveloperAsync(repository => repository.DeleteAsync(selected.IdDev));
        }

        private async Task ChangeDeveloperAsync(Func<IRepository<Developer>, Task<bool>> change)
        {
            if (_busy || _developerRepository is not { } repository)
                return;

            SetBusy(true);
            bool saved = false;

            try
            {
                saved = await change(repository);
                if (!saved)
                    MessageBox.Show(this, "Data developer tidak ditemukan.", "Data Developer");

                ShowDevelopers(await repository.GetAllAsync());
            }
            catch (Exception ex)
            {
                if (saved)
                {
                    _selectedDeveloper = null;
                    dgvPerformaTim.ClearSelection();
                }

                ShowError(saved ? "Data tersimpan, tetapi tabel gagal dimuat ulang" : "Perubahan gagal disimpan", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            _busy = busy;
            UseWaitCursor = busy;
            bool ready = !busy && _developerRepository is not null;
            grpDeveloper.Enabled = ready;
            grpKinerja.Enabled = ready;
            dgvPerformaTim.Enabled = ready;
            btnInsert.Enabled = ready;
            btnUpdate.Enabled = ready && _selectedDeveloper is not null;
            btnDelete.Enabled = ready && _selectedDeveloper is not null;
        }

        private void ShowError(string title, Exception error)
        {
            string message = error is PostgresException { SqlState: "P2001" } budgetError
                ? budgetError.MessageText
                : error.Message;
            MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void grpDeveloper_Enter(object sender, EventArgs e)
        {

        }
    }
}
