namespace FormDaftarFilm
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
            this.lblPilihFilm = new System.Windows.Forms.Label();
            this.lblGambarPoster = new System.Windows.Forms.Label();
            this.flowLayoutPanelFilm = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // lblPilihFilm
            // 
            this.lblPilihFilm.AutoSize = true;
            this.lblPilihFilm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPilihFilm.ForeColor = System.Drawing.Color.White;
            this.lblPilihFilm.Location = new System.Drawing.Point(301, 22);
            this.lblPilihFilm.Name = "lblPilihFilm";
            this.lblPilihFilm.Size = new System.Drawing.Size(222, 15);
            this.lblPilihFilm.TabIndex = 0;
            this.lblPilihFilm.Text = "🎬 PILIH FILM YANG INGIN DITONTON";
            // 
            // lblGambarPoster
            // 
            this.lblGambarPoster.AutoSize = true;
            this.lblGambarPoster.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGambarPoster.ForeColor = System.Drawing.Color.White;
            this.lblGambarPoster.Location = new System.Drawing.Point(23, 550);
            this.lblGambarPoster.Name = "lblGambarPoster";
            this.lblGambarPoster.Size = new System.Drawing.Size(260, 13);
            this.lblGambarPoster.TabIndex = 2;
            this.lblGambarPoster.Text = "[ Klik gambar poster untuk memulai pemesanan! ]";
            this.lblGambarPoster.Click += new System.EventHandler(this.lblGambarPoster_Click);
            // 
            // flowLayoutPanelFilm
            // 
            this.flowLayoutPanelFilm.AutoScroll = true;
            this.flowLayoutPanelFilm.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanelFilm.Location = new System.Drawing.Point(27, 68);
            this.flowLayoutPanelFilm.Name = "flowLayoutPanelFilm";
            this.flowLayoutPanelFilm.Size = new System.Drawing.Size(930, 479);
            this.flowLayoutPanelFilm.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(22)))), ((int)(((byte)(37)))));
            this.ClientSize = new System.Drawing.Size(980, 587);
            this.Controls.Add(this.flowLayoutPanelFilm);
            this.Controls.Add(this.lblGambarPoster);
            this.Controls.Add(this.lblPilihFilm);
            this.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form1";
            this.Text = "Form Daftar Film";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPilihFilm;
        private System.Windows.Forms.Label lblGambarPoster;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelFilm;
    }
}

