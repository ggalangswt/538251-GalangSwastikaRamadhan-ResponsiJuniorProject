namespace ResponsiJuniorProject
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            grpDeveloper = new GroupBox();
            lblNamaDeveloper = new Label();
            lblTitikDuaNamaDeveloper = new Label();
            txtNamaDeveloper = new TextBox();
            lblProyek = new Label();
            lblTitikDuaProyek = new Label();
            cmbProyek = new ComboBox();
            lblStatusKontrak = new Label();
            lblTitikDuaStatusKontrak = new Label();
            cmbStatusKontrak = new ComboBox();
            grpKinerja = new GroupBox();
            lblFiturSelesai = new Label();
            lblTitikDuaFiturSelesai = new Label();
            numFiturSelesai = new NumericUpDown();
            lblBantuanFitur = new Label();
            lblJumlahBug = new Label();
            lblTitikDuaJumlahBug = new Label();
            numJumlahBug = new NumericUpDown();
            lblBantuanBug = new Label();
            pnlAksi = new TableLayoutPanel();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            grpPerformaTim = new GroupBox();
            dgvPerformaTim = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colNamaDeveloper = new DataGridViewTextBoxColumn();
            colKontrak = new DataGridViewTextBoxColumn();
            colProyek = new DataGridViewTextBoxColumn();
            colJumlahFitur = new DataGridViewTextBoxColumn();
            colJumlahBug = new DataGridViewTextBoxColumn();
            colSkor = new DataGridViewTextBoxColumn();
            colTotalGaji = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grpDeveloper.SuspendLayout();
            grpKinerja.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numFiturSelesai).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numJumlahBug).BeginInit();
            pnlAksi.SuspendLayout();
            grpPerformaTim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPerformaTim).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(106, 54);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(373, 12);
            label1.Name = "label1";
            label1.Size = new Size(84, 23);
            label1.TabIndex = 1;
            label1.Text = "DevTrack";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(291, 46);
            label2.Name = "label2";
            label2.Size = new Size(256, 20);
            label2.TabIndex = 2;
            label2.Text = "Developer Team Performance Tracker";
            // 
            // grpDeveloper
            // 
            grpDeveloper.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDeveloper.Controls.Add(lblNamaDeveloper);
            grpDeveloper.Controls.Add(lblTitikDuaNamaDeveloper);
            grpDeveloper.Controls.Add(txtNamaDeveloper);
            grpDeveloper.Controls.Add(lblProyek);
            grpDeveloper.Controls.Add(lblTitikDuaProyek);
            grpDeveloper.Controls.Add(cmbProyek);
            grpDeveloper.Controls.Add(lblStatusKontrak);
            grpDeveloper.Controls.Add(lblTitikDuaStatusKontrak);
            grpDeveloper.Controls.Add(cmbStatusKontrak);
            grpDeveloper.Location = new Point(12, 82);
            grpDeveloper.Name = "grpDeveloper";
            grpDeveloper.Size = new Size(776, 148);
            grpDeveloper.TabIndex = 3;
            grpDeveloper.TabStop = false;
            grpDeveloper.Text = "DATA DEVELOPER";
            // 
            // lblNamaDeveloper
            // 
            lblNamaDeveloper.AutoSize = true;
            lblNamaDeveloper.Location = new Point(16, 32);
            lblNamaDeveloper.Name = "lblNamaDeveloper";
            lblNamaDeveloper.Size = new Size(122, 20);
            lblNamaDeveloper.TabIndex = 0;
            lblNamaDeveloper.Text = "&Nama Developer";
            // 
            // lblTitikDuaNamaDeveloper
            // 
            lblTitikDuaNamaDeveloper.AutoSize = true;
            lblTitikDuaNamaDeveloper.Location = new Point(153, 32);
            lblTitikDuaNamaDeveloper.Name = "lblTitikDuaNamaDeveloper";
            lblTitikDuaNamaDeveloper.Size = new Size(12, 20);
            lblTitikDuaNamaDeveloper.TabIndex = 6;
            lblTitikDuaNamaDeveloper.Text = ":";
            // 
            // txtNamaDeveloper
            // 
            txtNamaDeveloper.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNamaDeveloper.Location = new Point(174, 29);
            txtNamaDeveloper.MaxLength = 100;
            txtNamaDeveloper.Name = "txtNamaDeveloper";
            txtNamaDeveloper.Size = new Size(585, 27);
            txtNamaDeveloper.TabIndex = 1;
            // 
            // lblProyek
            // 
            lblProyek.AutoSize = true;
            lblProyek.Location = new Point(16, 69);
            lblProyek.Name = "lblProyek";
            lblProyek.Size = new Size(85, 20);
            lblProyek.TabIndex = 2;
            lblProyek.Text = "&Pilih Proyek";
            // 
            // lblTitikDuaProyek
            // 
            lblTitikDuaProyek.AutoSize = true;
            lblTitikDuaProyek.Location = new Point(153, 69);
            lblTitikDuaProyek.Name = "lblTitikDuaProyek";
            lblTitikDuaProyek.Size = new Size(12, 20);
            lblTitikDuaProyek.TabIndex = 7;
            lblTitikDuaProyek.Text = ":";
            // 
            // cmbProyek
            // 
            cmbProyek.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProyek.FormattingEnabled = true;
            cmbProyek.Location = new Point(174, 66);
            cmbProyek.Name = "cmbProyek";
            cmbProyek.Size = new Size(585, 28);
            cmbProyek.TabIndex = 3;
            // 
            // lblStatusKontrak
            // 
            lblStatusKontrak.AutoSize = true;
            lblStatusKontrak.Location = new Point(16, 106);
            lblStatusKontrak.Name = "lblStatusKontrak";
            lblStatusKontrak.Size = new Size(104, 20);
            lblStatusKontrak.TabIndex = 4;
            lblStatusKontrak.Text = "&Status Kontrak";
            // 
            // lblTitikDuaStatusKontrak
            // 
            lblTitikDuaStatusKontrak.AutoSize = true;
            lblTitikDuaStatusKontrak.Location = new Point(153, 106);
            lblTitikDuaStatusKontrak.Name = "lblTitikDuaStatusKontrak";
            lblTitikDuaStatusKontrak.Size = new Size(12, 20);
            lblTitikDuaStatusKontrak.TabIndex = 8;
            lblTitikDuaStatusKontrak.Text = ":";
            // 
            // cmbStatusKontrak
            // 
            cmbStatusKontrak.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbStatusKontrak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusKontrak.FormattingEnabled = true;
            cmbStatusKontrak.Items.AddRange(new object[] { "Fulltime", "Freelance" });
            cmbStatusKontrak.Location = new Point(174, 103);
            cmbStatusKontrak.Name = "cmbStatusKontrak";
            cmbStatusKontrak.Size = new Size(585, 28);
            cmbStatusKontrak.TabIndex = 5;
            // 
            // grpKinerja
            // 
            grpKinerja.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpKinerja.Controls.Add(lblFiturSelesai);
            grpKinerja.Controls.Add(lblTitikDuaFiturSelesai);
            grpKinerja.Controls.Add(numFiturSelesai);
            grpKinerja.Controls.Add(lblBantuanFitur);
            grpKinerja.Controls.Add(lblJumlahBug);
            grpKinerja.Controls.Add(lblTitikDuaJumlahBug);
            grpKinerja.Controls.Add(numJumlahBug);
            grpKinerja.Controls.Add(lblBantuanBug);
            grpKinerja.Location = new Point(12, 241);
            grpKinerja.Name = "grpKinerja";
            grpKinerja.Size = new Size(776, 107);
            grpKinerja.TabIndex = 4;
            grpKinerja.TabStop = false;
            grpKinerja.Text = "DATA KINERJA";
            // 
            // lblFiturSelesai
            // 
            lblFiturSelesai.AutoSize = true;
            lblFiturSelesai.Location = new Point(16, 31);
            lblFiturSelesai.Name = "lblFiturSelesai";
            lblFiturSelesai.Size = new Size(88, 20);
            lblFiturSelesai.TabIndex = 0;
            lblFiturSelesai.Text = "&Fitur Selesai";
            // 
            // lblTitikDuaFiturSelesai
            // 
            lblTitikDuaFiturSelesai.AutoSize = true;
            lblTitikDuaFiturSelesai.Location = new Point(153, 31);
            lblTitikDuaFiturSelesai.Name = "lblTitikDuaFiturSelesai";
            lblTitikDuaFiturSelesai.Size = new Size(12, 20);
            lblTitikDuaFiturSelesai.TabIndex = 6;
            lblTitikDuaFiturSelesai.Text = ":";
            // 
            // numFiturSelesai
            // 
            numFiturSelesai.Location = new Point(174, 28);
            numFiturSelesai.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            numFiturSelesai.Name = "numFiturSelesai";
            numFiturSelesai.Size = new Size(122, 27);
            numFiturSelesai.TabIndex = 1;
            // 
            // lblBantuanFitur
            // 
            lblBantuanFitur.AutoSize = true;
            lblBantuanFitur.Location = new Point(311, 31);
            lblBantuanFitur.Name = "lblBantuanFitur";
            lblBantuanFitur.Size = new Size(178, 20);
            lblBantuanFitur.TabIndex = 2;
            lblBantuanFitur.Text = "Jumlah fitur yg dikerjakan";
            // 
            // lblJumlahBug
            // 
            lblJumlahBug.AutoSize = true;
            lblJumlahBug.Location = new Point(16, 68);
            lblJumlahBug.Name = "lblJumlahBug";
            lblJumlahBug.Size = new Size(85, 20);
            lblJumlahBug.TabIndex = 3;
            lblJumlahBug.Text = "&Jumlah Bug";
            // 
            // lblTitikDuaJumlahBug
            // 
            lblTitikDuaJumlahBug.AutoSize = true;
            lblTitikDuaJumlahBug.Location = new Point(153, 68);
            lblTitikDuaJumlahBug.Name = "lblTitikDuaJumlahBug";
            lblTitikDuaJumlahBug.Size = new Size(12, 20);
            lblTitikDuaJumlahBug.TabIndex = 7;
            lblTitikDuaJumlahBug.Text = ":";
            // 
            // numJumlahBug
            // 
            numJumlahBug.Location = new Point(174, 65);
            numJumlahBug.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            numJumlahBug.Name = "numJumlahBug";
            numJumlahBug.Size = new Size(122, 27);
            numJumlahBug.TabIndex = 4;
            // 
            // lblBantuanBug
            // 
            lblBantuanBug.AutoSize = true;
            lblBantuanBug.Location = new Point(311, 68);
            lblBantuanBug.Name = "lblBantuanBug";
            lblBantuanBug.Size = new Size(179, 20);
            lblBantuanBug.TabIndex = 5;
            lblBantuanBug.Text = "Jumlah bug yg ditemukan";
            // 
            // pnlAksi
            // 
            pnlAksi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlAksi.ColumnCount = 3;
            pnlAksi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            pnlAksi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            pnlAksi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
            pnlAksi.Controls.Add(btnInsert, 0, 0);
            pnlAksi.Controls.Add(btnUpdate, 1, 0);
            pnlAksi.Controls.Add(btnDelete, 2, 0);
            pnlAksi.Location = new Point(12, 356);
            pnlAksi.Name = "pnlAksi";
            pnlAksi.RowCount = 1;
            pnlAksi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlAksi.Size = new Size(776, 40);
            pnlAksi.TabIndex = 5;
            // 
            // btnInsert
            // 
            btnInsert.Dock = DockStyle.Fill;
            btnInsert.Location = new Point(0, 0);
            btnInsert.Margin = new Padding(0, 0, 4, 0);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(254, 40);
            btnInsert.TabIndex = 0;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.Location = new Point(262, 0);
            btnUpdate.Margin = new Padding(4, 0, 4, 0);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(250, 40);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Location = new Point(520, 0);
            btnDelete.Margin = new Padding(4, 0, 0, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(256, 40);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // grpPerformaTim
            // 
            grpPerformaTim.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpPerformaTim.Controls.Add(dgvPerformaTim);
            grpPerformaTim.Location = new Point(12, 407);
            grpPerformaTim.Name = "grpPerformaTim";
            grpPerformaTim.Size = new Size(776, 269);
            grpPerformaTim.TabIndex = 6;
            grpPerformaTim.TabStop = false;
            grpPerformaTim.Text = "DATA PERFORMA TIM";
            // 
            // dgvPerformaTim
            // 
            dgvPerformaTim.AllowUserToAddRows = false;
            dgvPerformaTim.AllowUserToDeleteRows = false;
            dgvPerformaTim.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPerformaTim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPerformaTim.ColumnHeadersHeight = 29;
            dgvPerformaTim.Columns.AddRange(new DataGridViewColumn[] { colId, colNamaDeveloper, colKontrak, colProyek, colJumlahFitur, colJumlahBug, colSkor, colTotalGaji });
            dgvPerformaTim.Location = new Point(12, 28);
            dgvPerformaTim.MultiSelect = false;
            dgvPerformaTim.Name = "dgvPerformaTim";
            dgvPerformaTim.ReadOnly = true;
            dgvPerformaTim.RowHeadersVisible = false;
            dgvPerformaTim.RowHeadersWidth = 51;
            dgvPerformaTim.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPerformaTim.Size = new Size(752, 229);
            dgvPerformaTim.TabIndex = 0;
            // 
            // colId
            // 
            colId.DataPropertyName = "IdDev";
            colId.FillWeight = 48F;
            colId.HeaderText = "ID";
            colId.MinimumWidth = 44;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colNamaDeveloper
            // 
            colNamaDeveloper.DataPropertyName = "NamaDeveloper";
            colNamaDeveloper.FillWeight = 137F;
            colNamaDeveloper.HeaderText = "Nama Developer";
            colNamaDeveloper.MinimumWidth = 120;
            colNamaDeveloper.Name = "colNamaDeveloper";
            colNamaDeveloper.ReadOnly = true;
            // 
            // colKontrak
            // 
            colKontrak.DataPropertyName = "StatusKontrak";
            colKontrak.FillWeight = 91F;
            colKontrak.HeaderText = "Kontrak";
            colKontrak.MinimumWidth = 82;
            colKontrak.Name = "colKontrak";
            colKontrak.ReadOnly = true;
            // 
            // colProyek
            // 
            colProyek.DataPropertyName = "NamaProyek";
            colProyek.FillWeight = 145F;
            colProyek.HeaderText = "Proyek";
            colProyek.MinimumWidth = 112;
            colProyek.Name = "colProyek";
            colProyek.ReadOnly = true;
            // 
            // colJumlahFitur
            // 
            colJumlahFitur.DataPropertyName = "JumlahFitur";
            colJumlahFitur.FillWeight = 85F;
            colJumlahFitur.HeaderText = "Jumlah Fitur";
            colJumlahFitur.MinimumWidth = 75;
            colJumlahFitur.Name = "colJumlahFitur";
            colJumlahFitur.ReadOnly = true;
            // 
            // colJumlahBug
            // 
            colJumlahBug.DataPropertyName = "JumlahBug";
            colJumlahBug.FillWeight = 85F;
            colJumlahBug.HeaderText = "Jumlah Bug";
            colJumlahBug.MinimumWidth = 75;
            colJumlahBug.Name = "colJumlahBug";
            colJumlahBug.ReadOnly = true;
            //
            // colSkor
            //
            colSkor.DataPropertyName = "Skor";
            colSkor.FillWeight = 58F;
            colSkor.HeaderText = "Skor";
            colSkor.MinimumWidth = 55;
            colSkor.Name = "colSkor";
            colSkor.ReadOnly = true;
            //
            // colTotalGaji
            //
            colTotalGaji.DataPropertyName = "TotalGaji";
            colTotalGaji.FillWeight = 115F;
            colTotalGaji.HeaderText = "Total Gaji";
            colTotalGaji.MinimumWidth = 110;
            colTotalGaji.Name = "colTotalGaji";
            colTotalGaji.ReadOnly = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 688);
            Controls.Add(grpPerformaTim);
            Controls.Add(pnlAksi);
            Controls.Add(grpKinerja);
            Controls.Add(grpDeveloper);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            MinimumSize = new Size(650, 610);
            Name = "Form1";
            Text = "Developer Team Performance Tracker";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grpDeveloper.ResumeLayout(false);
            grpDeveloper.PerformLayout();
            grpKinerja.ResumeLayout(false);
            grpKinerja.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numFiturSelesai).EndInit();
            ((System.ComponentModel.ISupportInitialize)numJumlahBug).EndInit();
            pnlAksi.ResumeLayout(false);
            grpPerformaTim.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPerformaTim).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private GroupBox grpDeveloper;
        private Label lblNamaDeveloper;
        private Label lblTitikDuaNamaDeveloper;
        private TextBox txtNamaDeveloper;
        private Label lblProyek;
        private Label lblTitikDuaProyek;
        private ComboBox cmbProyek;
        private Label lblStatusKontrak;
        private Label lblTitikDuaStatusKontrak;
        private ComboBox cmbStatusKontrak;
        private GroupBox grpKinerja;
        private Label lblFiturSelesai;
        private Label lblTitikDuaFiturSelesai;
        private NumericUpDown numFiturSelesai;
        private Label lblBantuanFitur;
        private Label lblJumlahBug;
        private Label lblTitikDuaJumlahBug;
        private NumericUpDown numJumlahBug;
        private Label lblBantuanBug;
        private TableLayoutPanel pnlAksi;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private GroupBox grpPerformaTim;
        private DataGridView dgvPerformaTim;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colNamaDeveloper;
        private DataGridViewTextBoxColumn colKontrak;
        private DataGridViewTextBoxColumn colProyek;
        private DataGridViewTextBoxColumn colJumlahFitur;
        private DataGridViewTextBoxColumn colJumlahBug;
        private DataGridViewTextBoxColumn colSkor;
        private DataGridViewTextBoxColumn colTotalGaji;
    }
}
