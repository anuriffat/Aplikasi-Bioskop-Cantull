namespace HalamanAdmin_User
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnAdmin = new System.Windows.Forms.Button();
            this.btnUser = new System.Windows.Forms.Button();
            this.lblModeAkses = new System.Windows.Forms.Label();
            this.lblBioskop = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(34)))), ((int)(((byte)(54)))));
            this.panel1.Controls.Add(this.btnAdmin);
            this.panel1.Controls.Add(this.btnUser);
            this.panel1.Controls.Add(this.lblModeAkses);
            this.panel1.Controls.Add(this.lblBioskop);
            this.panel1.Location = new System.Drawing.Point(150, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(481, 393);
            this.panel1.TabIndex = 0;
            // 
            // btnAdmin
            // 
            this.btnAdmin.FlatAppearance.BorderSize = 0;
            this.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdmin.ForeColor = System.Drawing.Color.White;
            this.btnAdmin.Location = new System.Drawing.Point(97, 265);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new System.Drawing.Size(298, 35);
            this.btnAdmin.TabIndex = 3;
            this.btnAdmin.Text = "🔐  LOGIN SEBAGAI ADMIN";
            this.btnAdmin.UseVisualStyleBackColor = true;
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);
            // 
            // btnUser
            // 
            this.btnUser.FlatAppearance.BorderSize = 0;
            this.btnUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUser.ForeColor = System.Drawing.Color.White;
            this.btnUser.Location = new System.Drawing.Point(97, 202);
            this.btnUser.Name = "btnUser";
            this.btnUser.Size = new System.Drawing.Size(298, 35);
            this.btnUser.TabIndex = 2;
            this.btnUser.Text = "🎟️  LOGIN SEBAGAI USER ";
            this.btnUser.UseVisualStyleBackColor = true;
            this.btnUser.Click += new System.EventHandler(this.btnUser_Click);
            // 
            // lblModeAkses
            // 
            this.lblModeAkses.AutoSize = true;
            this.lblModeAkses.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModeAkses.Location = new System.Drawing.Point(143, 152);
            this.lblModeAkses.Name = "lblModeAkses";
            this.lblModeAkses.Size = new System.Drawing.Size(218, 21);
            this.lblModeAkses.TabIndex = 1;
            this.lblModeAkses.Text = "Silahkan Pilih Mode Akses :";
            // 
            // lblBioskop
            // 
            this.lblBioskop.AutoSize = true;
            this.lblBioskop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBioskop.Location = new System.Drawing.Point(164, 56);
            this.lblBioskop.Name = "lblBioskop";
            this.lblBioskop.Size = new System.Drawing.Size(175, 25);
            this.lblBioskop.TabIndex = 0;
            this.lblBioskop.Text = "BIOSKOP CANTULL";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(22)))), ((int)(((byte)(37)))));
            this.ClientSize = new System.Drawing.Size(800, 472);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Halaman Admin_User";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblBioskop;
        private System.Windows.Forms.Button btnUser;
        private System.Windows.Forms.Label lblModeAkses;
        private System.Windows.Forms.Button btnAdmin;
    }
}

