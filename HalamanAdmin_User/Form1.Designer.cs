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
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(34)))), ((int)(((byte)(52)))));
            this.panel1.Controls.Add(this.btnAdmin);
            this.panel1.Controls.Add(this.btnUser);
            this.panel1.Controls.Add(this.lblModeAkses);
            this.panel1.Controls.Add(this.lblBioskop);
            this.panel1.Location = new System.Drawing.Point(110, 40);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(420, 340);
            this.panel1.TabIndex = 0;
            // 
            // btnAdmin
            // 
            this.btnAdmin.FlatAppearance.BorderSize = 0;
            this.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdmin.ForeColor = System.Drawing.Color.White;
            this.btnAdmin.Location = new System.Drawing.Point(40, 232);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new System.Drawing.Size(340, 56);
            this.btnAdmin.TabIndex = 3;
            this.btnAdmin.Text = "Masuk sebagai Admin";
            this.btnAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(92)))));
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);
            // 
            // btnUser
            // 
            this.btnUser.FlatAppearance.BorderSize = 0;
            this.btnUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUser.ForeColor = System.Drawing.Color.White;
            this.btnUser.Location = new System.Drawing.Point(40, 156);
            this.btnUser.Name = "btnUser";
            this.btnUser.Size = new System.Drawing.Size(340, 56);
            this.btnUser.TabIndex = 2;
            this.btnUser.Text = "Masuk sebagai User";
            this.btnUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(115)))), ((int)(((byte)(22)))));
            this.btnUser.Click += new System.EventHandler(this.btnUser_Click);
            // 
            // lblModeAkses
            // 
            this.lblModeAkses.AutoSize = false;
            this.lblModeAkses.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModeAkses.Location = new System.Drawing.Point(0, 94);
            this.lblModeAkses.Name = "lblModeAkses";
            this.lblModeAkses.Size = new System.Drawing.Size(420, 24);
            this.lblModeAkses.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblModeAkses.Text = "Silakan pilih mode akses";
            // 
            // lblBioskop
            // 
            this.lblBioskop.AutoSize = false;
            this.lblBioskop.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBioskop.Location = new System.Drawing.Point(0, 36);
            this.lblBioskop.Name = "lblBioskop";
            this.lblBioskop.Size = new System.Drawing.Size(420, 52);
            this.lblBioskop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBioskop.Text = "BIOSKOP CANTULL";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(20)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(640, 420);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bioskop Cantull";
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

