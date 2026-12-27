namespace PL
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnHapusFile = new System.Windows.Forms.Button();
            this.btnUbahData = new System.Windows.Forms.Button();
            this.btnTambahFilm = new System.Windows.Forms.Button();
            this.btnCari = new System.Windows.Forms.Button();
            this.txtGambar = new System.Windows.Forms.TextBox();
            this.txtHarga = new System.Windows.Forms.TextBox();
            this.txtGenre = new System.Windows.Forms.TextBox();
            this.txtJudul = new System.Windows.Forms.TextBox();
            this.lblGambarPoster = new System.Windows.Forms.Label();
            this.lblHargaTiket = new System.Windows.Forms.Label();
            this.lblGenre = new System.Windows.Forms.Label();
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblInputData = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDaftarFilm = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnResetKursi = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(34)))), ((int)(((byte)(52)))));
            this.panel1.Controls.Add(this.btnResetKursi);
            this.panel1.Controls.Add(this.btnHapusFile);
            this.panel1.Controls.Add(this.btnUbahData);
            this.panel1.Controls.Add(this.btnTambahFilm);
            this.panel1.Controls.Add(this.btnCari);
            this.panel1.Controls.Add(this.txtGambar);
            this.panel1.Controls.Add(this.txtHarga);
            this.panel1.Controls.Add(this.txtGenre);
            this.panel1.Controls.Add(this.txtJudul);
            this.panel1.Controls.Add(this.lblGambarPoster);
            this.panel1.Controls.Add(this.lblHargaTiket);
            this.panel1.Controls.Add(this.lblGenre);
            this.panel1.Controls.Add(this.lblJudul);
            this.panel1.Controls.Add(this.lblInputData);
            this.panel1.Location = new System.Drawing.Point(20, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(380, 466);
            this.panel1.TabIndex = 0;
            // 
            // btnHapusFile
            // 
            this.btnHapusFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnHapusFile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnHapusFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHapusFile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHapusFile.ForeColor = System.Drawing.Color.White;
            this.btnHapusFile.Location = new System.Drawing.Point(24, 406);
            this.btnHapusFile.Name = "btnHapusFile";
            this.btnHapusFile.Size = new System.Drawing.Size(162, 40);
            this.btnHapusFile.TabIndex = 12;
            this.btnHapusFile.Text = "Hapus Film";
            this.btnHapusFile.UseVisualStyleBackColor = false;
            this.btnHapusFile.Click += new System.EventHandler(this.btnHapusFile_Click);
            // 
            // btnUbahData
            // 
            this.btnUbahData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnUbahData.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnUbahData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUbahData.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUbahData.ForeColor = System.Drawing.Color.White;
            this.btnUbahData.Location = new System.Drawing.Point(24, 358);
            this.btnUbahData.Name = "btnUbahData";
            this.btnUbahData.Size = new System.Drawing.Size(332, 40);
            this.btnUbahData.TabIndex = 11;
            this.btnUbahData.Text = "Ubah Data";
            this.btnUbahData.UseVisualStyleBackColor = false;
            this.btnUbahData.Click += new System.EventHandler(this.btnUbahData_Click);
            // 
            // btnTambahFilm
            // 
            this.btnTambahFilm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnTambahFilm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnTambahFilm.FlatAppearance.BorderSize = 1;
            this.btnTambahFilm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTambahFilm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTambahFilm.ForeColor = System.Drawing.Color.White;
            this.btnTambahFilm.Location = new System.Drawing.Point(24, 310);
            this.btnTambahFilm.Name = "btnTambahFilm";
            this.btnTambahFilm.Size = new System.Drawing.Size(332, 40);
            this.btnTambahFilm.TabIndex = 10;
            this.btnTambahFilm.Text = "+ Tambah Film";
            this.btnTambahFilm.UseVisualStyleBackColor = false;
            this.btnTambahFilm.Click += new System.EventHandler(this.btnTambahFilm_Click);
            // 
            // btnCari
            // 
            this.btnCari.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCari.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCari.ForeColor = System.Drawing.Color.White;
            this.btnCari.Location = new System.Drawing.Point(258, 258);
            this.btnCari.Name = "btnCari";
            this.btnCari.Size = new System.Drawing.Size(98, 30);
            this.btnCari.TabIndex = 9;
            this.btnCari.Text = "Cari File..";
            this.btnCari.UseVisualStyleBackColor = true;
            this.btnCari.Click += new System.EventHandler(this.btnCari_Click);
            // 
            // txtGambar
            // 
            this.txtGambar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(46)))), ((int)(((byte)(68)))));
            this.txtGambar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGambar.ForeColor = System.Drawing.Color.White;
            this.txtGambar.Location = new System.Drawing.Point(24, 260);
            this.txtGambar.Name = "txtGambar";
            this.txtGambar.Size = new System.Drawing.Size(226, 25);
            this.txtGambar.TabIndex = 8;
            // 
            // txtHarga
            // 
            this.txtHarga.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(46)))), ((int)(((byte)(68)))));
            this.txtHarga.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHarga.ForeColor = System.Drawing.Color.White;
            this.txtHarga.Location = new System.Drawing.Point(24, 202);
            this.txtHarga.Name = "txtHarga";
            this.txtHarga.Size = new System.Drawing.Size(332, 25);
            this.txtHarga.TabIndex = 7;
            // 
            // txtGenre
            // 
            this.txtGenre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(46)))), ((int)(((byte)(68)))));
            this.txtGenre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGenre.ForeColor = System.Drawing.Color.White;
            this.txtGenre.Location = new System.Drawing.Point(24, 144);
            this.txtGenre.Name = "txtGenre";
            this.txtGenre.Size = new System.Drawing.Size(332, 25);
            this.txtGenre.TabIndex = 6;
            // 
            // txtJudul
            // 
            this.txtJudul.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(46)))), ((int)(((byte)(68)))));
            this.txtJudul.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtJudul.ForeColor = System.Drawing.Color.White;
            this.txtJudul.Location = new System.Drawing.Point(24, 86);
            this.txtJudul.Name = "txtJudul";
            this.txtJudul.Size = new System.Drawing.Size(332, 25);
            this.txtJudul.TabIndex = 5;
            // 
            // lblGambarPoster
            // 
            this.lblGambarPoster.AutoSize = true;
            this.lblGambarPoster.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGambarPoster.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblGambarPoster.Location = new System.Drawing.Point(22, 238);
            this.lblGambarPoster.Name = "lblGambarPoster";
            this.lblGambarPoster.Size = new System.Drawing.Size(82, 13);
            this.lblGambarPoster.TabIndex = 4;
            this.lblGambarPoster.Text = "Gambar Poster";
            // 
            // lblHargaTiket
            // 
            this.lblHargaTiket.AutoSize = true;
            this.lblHargaTiket.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHargaTiket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblHargaTiket.Location = new System.Drawing.Point(22, 180);
            this.lblHargaTiket.Name = "lblHargaTiket";
            this.lblHargaTiket.Size = new System.Drawing.Size(65, 13);
            this.lblHargaTiket.TabIndex = 3;
            this.lblHargaTiket.Text = "Harga Tiket";
            // 
            // lblGenre
            // 
            this.lblGenre.AutoSize = true;
            this.lblGenre.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblGenre.Location = new System.Drawing.Point(22, 122);
            this.lblGenre.Name = "lblGenre";
            this.lblGenre.Size = new System.Drawing.Size(38, 13);
            this.lblGenre.TabIndex = 2;
            this.lblGenre.Text = "Genre";
            // 
            // lblJudul
            // 
            this.lblJudul.AutoSize = true;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudul.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblJudul.Location = new System.Drawing.Point(22, 64);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(59, 13);
            this.lblJudul.TabIndex = 1;
            this.lblJudul.Text = "Judul Film";
            // 
            // lblInputData
            // 
            this.lblInputData.AutoSize = true;
            this.lblInputData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(34)))), ((int)(((byte)(52)))));
            this.lblInputData.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInputData.ForeColor = System.Drawing.Color.White;
            this.lblInputData.Location = new System.Drawing.Point(20, 18);
            this.lblInputData.Name = "lblInputData";
            this.lblInputData.Size = new System.Drawing.Size(116, 13);
            this.lblInputData.TabIndex = 0;
            this.lblInputData.Text = "Input Data Film";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(34)))), ((int)(((byte)(52)))));
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Controls.Add(this.lblDaftarFilm);
            this.panel2.Location = new System.Drawing.Point(420, 20);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(740, 524);
            this.panel2.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(34)))), ((int)(((byte)(52)))));
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeight = 38;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(34)))), ((int)(((byte)(52)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(92)))));
            this.dataGridView1.Location = new System.Drawing.Point(20, 62);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.RowTemplate.Height = 34;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.Size = new System.Drawing.Size(700, 442);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "ID Film";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.Width = 80;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Judul Film";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.Width = 280;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Genre";
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            this.Column3.Width = 200;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Harga Tiket";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            this.Column4.Width = 122;
            // 
            // lblDaftarFilm
            // 
            this.lblDaftarFilm.AutoSize = true;
            this.lblDaftarFilm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(34)))), ((int)(((byte)(52)))));
            this.lblDaftarFilm.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDaftarFilm.ForeColor = System.Drawing.Color.White;
            this.lblDaftarFilm.Location = new System.Drawing.Point(20, 18);
            this.lblDaftarFilm.Name = "lblDaftarFilm";
            this.lblDaftarFilm.Size = new System.Drawing.Size(127, 13);
            this.lblDaftarFilm.TabIndex = 0;
            this.lblDaftarFilm.Text = "Daftar Film Aktif";
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(92)))));
            this.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(92)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(20, 504);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(120, 40);
            this.btnLogout.TabIndex = 13;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnResetKursi
            // 
            this.btnResetKursi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(34)))), ((int)(((byte)(52)))));
            this.btnResetKursi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnResetKursi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetKursi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetKursi.ForeColor = System.Drawing.Color.White;
            this.btnResetKursi.Location = new System.Drawing.Point(194, 406);
            this.btnResetKursi.Name = "btnResetKursi";
            this.btnResetKursi.Size = new System.Drawing.Size(162, 40);
            this.btnResetKursi.TabIndex = 13;
            this.btnResetKursi.Text = "Reset Kursi";
            this.btnResetKursi.UseVisualStyleBackColor = false;
            this.btnResetKursi.Click += new System.EventHandler(this.btnResetKursi_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(20)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(1180, 564);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin - Kelola Data Film";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblInputData;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblDaftarFilm;
        private System.Windows.Forms.TextBox txtGambar;
        private System.Windows.Forms.TextBox txtHarga;
        private System.Windows.Forms.TextBox txtGenre;
        private System.Windows.Forms.TextBox txtJudul;
        private System.Windows.Forms.Label lblGambarPoster;
        private System.Windows.Forms.Label lblHargaTiket;
        private System.Windows.Forms.Label lblGenre;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Button btnHapusFile;
        private System.Windows.Forms.Button btnUbahData;
        private System.Windows.Forms.Button btnTambahFilm;
        private System.Windows.Forms.Button btnCari;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.Button btnResetKursi;
    }
}

