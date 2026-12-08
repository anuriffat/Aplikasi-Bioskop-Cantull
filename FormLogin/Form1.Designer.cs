namespace FormLogin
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
            this.lblFormLogin = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkSelect = new System.Windows.Forms.CheckBox();
            this.btnLOGINADMIN = new System.Windows.Forms.Button();
            this.lblSaver = new System.Windows.Forms.Label();
            this.btnMasukTnpaLogin = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(34)))), ((int)(((byte)(54)))));
            this.panel1.Controls.Add(this.lblSaver);
            this.panel1.Controls.Add(this.btnLOGINADMIN);
            this.panel1.Controls.Add(this.chkSelect);
            this.panel1.Controls.Add(this.txtPassword);
            this.panel1.Controls.Add(this.txtUsername);
            this.panel1.Controls.Add(this.lblPassword);
            this.panel1.Controls.Add(this.lblUsername);
            this.panel1.Location = new System.Drawing.Point(67, 50);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(358, 378);
            this.panel1.TabIndex = 0;
            // 
            // lblFormLogin
            // 
            this.lblFormLogin.AutoSize = true;
            this.lblFormLogin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormLogin.ForeColor = System.Drawing.Color.White;
            this.lblFormLogin.Location = new System.Drawing.Point(61, 17);
            this.lblFormLogin.Name = "lblFormLogin";
            this.lblFormLogin.Size = new System.Drawing.Size(107, 25);
            this.lblFormLogin.TabIndex = 1;
            this.lblFormLogin.Text = "Form Login";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.ForeColor = System.Drawing.Color.White;
            this.lblUsername.Location = new System.Drawing.Point(12, 33);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(97, 25);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Username";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.Color.White;
            this.lblPassword.Location = new System.Drawing.Point(14, 109);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(92, 25);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Password";
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(19)))), ((int)(((byte)(31)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.Location = new System.Drawing.Point(17, 64);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(322, 29);
            this.txtUsername.TabIndex = 4;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(19)))), ((int)(((byte)(31)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.Location = new System.Drawing.Point(17, 137);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(322, 26);
            this.txtPassword.TabIndex = 5;
            // 
            // chkSelect
            // 
            this.chkSelect.AutoSize = true;
            this.chkSelect.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSelect.ForeColor = System.Drawing.Color.White;
            this.chkSelect.Location = new System.Drawing.Point(17, 193);
            this.chkSelect.Name = "chkSelect";
            this.chkSelect.Size = new System.Drawing.Size(171, 25);
            this.chkSelect.TabIndex = 6;
            this.chkSelect.Text = "Select about Login?";
            this.chkSelect.UseVisualStyleBackColor = true;
            // 
            // btnLOGINADMIN
            // 
            this.btnLOGINADMIN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(102)))), ((int)(((byte)(0)))));
            this.btnLOGINADMIN.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLOGINADMIN.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLOGINADMIN.ForeColor = System.Drawing.Color.White;
            this.btnLOGINADMIN.Location = new System.Drawing.Point(17, 250);
            this.btnLOGINADMIN.Name = "btnLOGINADMIN";
            this.btnLOGINADMIN.Size = new System.Drawing.Size(322, 34);
            this.btnLOGINADMIN.TabIndex = 7;
            this.btnLOGINADMIN.Text = "LOGIN ADMIN";
            this.btnLOGINADMIN.UseVisualStyleBackColor = false;
            // 
            // lblSaver
            // 
            this.lblSaver.AutoSize = true;
            this.lblSaver.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaver.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(144)))), ((int)(((byte)(226)))));
            this.lblSaver.Location = new System.Drawing.Point(106, 286);
            this.lblSaver.Name = "lblSaver";
            this.lblSaver.Size = new System.Drawing.Size(114, 19);
            this.lblSaver.TabIndex = 8;
            this.lblSaver.Text = "Saver FomViews?";
            // 
            // btnMasukTnpaLogin
            // 
            this.btnMasukTnpaLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(34)))), ((int)(((byte)(54)))));
            this.btnMasukTnpaLogin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMasukTnpaLogin.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMasukTnpaLogin.ForeColor = System.Drawing.Color.White;
            this.btnMasukTnpaLogin.Location = new System.Drawing.Point(504, 436);
            this.btnMasukTnpaLogin.Name = "btnMasukTnpaLogin";
            this.btnMasukTnpaLogin.Size = new System.Drawing.Size(322, 34);
            this.btnMasukTnpaLogin.TabIndex = 9;
            this.btnMasukTnpaLogin.Text = "MASUK MODE KASIR (TANPA LOGIN)";
            this.btnMasukTnpaLogin.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::FormLogin.Properties.Resources.download__4_;
            this.pictureBox1.Location = new System.Drawing.Point(488, 50);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(353, 378);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(22)))), ((int)(((byte)(37)))));
            this.ClientSize = new System.Drawing.Size(898, 482);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnMasukTnpaLogin);
            this.Controls.Add(this.lblFormLogin);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormLogin";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblFormLogin;
        private System.Windows.Forms.Button btnLOGINADMIN;
        private System.Windows.Forms.CheckBox chkSelect;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblSaver;
        private System.Windows.Forms.Button btnMasukTnpaLogin;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

