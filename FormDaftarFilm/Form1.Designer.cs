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
            this.lblPilihFilm.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPilihFilm.ForeColor = System.Drawing.Color.White;
            this.lblPilihFilm.Location = new System.Drawing.Point(38, 20);
            this.lblPilihFilm.Name = "lblPilihFilm";
            this.lblPilihFilm.TabIndex = 0;
            this.lblPilihFilm.Text = "Pilih Film yang Ingin Ditonton";
            // 
            // lblGambarPoster
            // 
            this.lblGambarPoster.AutoSize = true;
            this.lblGambarPoster.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGambarPoster.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblGambarPoster.Location = new System.Drawing.Point(42, 58);
            this.lblGambarPoster.Name = "lblGambarPoster";
            this.lblGambarPoster.Size = new System.Drawing.Size(260, 13);
            this.lblGambarPoster.TabIndex = 2;
            this.lblGambarPoster.Text = "Klik poster untuk mulai memesan";
            this.lblGambarPoster.Click += new System.EventHandler(this.lblGambarPoster_Click);
            // 
            // flowLayoutPanelFilm
            // 
            this.flowLayoutPanelFilm.AutoScroll = true;
            this.flowLayoutPanelFilm.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanelFilm.Location = new System.Drawing.Point(32, 96);
            this.flowLayoutPanelFilm.Name = "flowLayoutPanelFilm";
            this.flowLayoutPanelFilm.Size = new System.Drawing.Size(916, 534);
            this.flowLayoutPanelFilm.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(20)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(980, 650);
            this.Controls.Add(this.flowLayoutPanelFilm);
            this.Controls.Add(this.lblGambarPoster);
            this.Controls.Add(this.lblPilihFilm);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Daftar Film";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPilihFilm;
        private System.Windows.Forms.Label lblGambarPoster;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelFilm;
    }
}

