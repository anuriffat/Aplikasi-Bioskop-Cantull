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
            this.lblSaver = new System.Windows.Forms.Label();
            this.btnLOGINADMIN = new System.Windows.Forms.Button();
            this.chkSelect = new System.Windows.Forms.CheckBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblFormLogin = new System.Windows.Forms.Label();
            this.btnMasukTnpaLogin = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(34)))), ((int)(((byte)(52)))));
            this.panel1.Controls.Add(this.lblSaver);
            this.panel1.Controls.Add(this.btnLOGINADMIN);
            this.panel1.Controls.Add(this.chkSelect);
            this.panel1.Controls.Add(this.txtPassword);
            this.panel1.Controls.Add(this.txtUsername);
            this.panel1.Controls.Add(this.lblPassword);
            this.panel1.Controls.Add(this.lblUsername);
            this.panel1.Location = new System.Drawing.Point(40, 86);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(320, 258);
            this.panel1.TabIndex = 0;
            // 
            // lblSaver
            // 
            this.lblSaver.AutoSize = true;
            this.lblSaver.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaver.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(144)))), ((int)(((byte)(226)))));
            this.lblSaver.Location = new System.Drawing.Point(22, 170);
            this.lblSaver.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSaver.Name = "lblSaver";
            this.lblSaver.Size = new System.Drawing.Size(0, 12);
            this.lblSaver.TabIndex = 8;
            // 
            // btnLOGINADMIN
            // 
            this.btnLOGINADMIN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(115)))), ((int)(((byte)(22)))));
            this.btnLOGINADMIN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLOGINADMIN.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLOGINADMIN.ForeColor = System.Drawing.Color.White;
            this.btnLOGINADMIN.Location = new System.Drawing.Point(22, 190);
            this.btnLOGINADMIN.FlatAppearance.BorderSize = 0;
            this.btnLOGINADMIN.Name = "btnLOGINADMIN";
            this.btnLOGINADMIN.Size = new System.Drawing.Size(276, 44);
            this.btnLOGINADMIN.TabIndex = 7;
            this.btnLOGINADMIN.Text = "Login";
            this.btnLOGINADMIN.UseVisualStyleBackColor = false;
            this.btnLOGINADMIN.Click += new System.EventHandler(this.btnLOGINADMIN_Click);
            // 
            // chkSelect
            // 
            this.chkSelect.AutoSize = true;
            this.chkSelect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSelect.ForeColor = System.Drawing.Color.White;
            this.chkSelect.Location = new System.Drawing.Point(22, 144);
            this.chkSelect.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkSelect.Name = "chkSelect";
            this.chkSelect.Size = new System.Drawing.Size(127, 17);
            this.chkSelect.TabIndex = 6;
            this.chkSelect.Text = "Tampilkan password";
            this.chkSelect.UseVisualStyleBackColor = true;
            this.chkSelect.CheckedChanged += new System.EventHandler(this.chkSelect_CheckedChanged);
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(46)))), ((int)(((byte)(68)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.Location = new System.Drawing.Point(22, 104);
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(276, 27);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(46)))), ((int)(((byte)(68)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.Location = new System.Drawing.Point(22, 42);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(276, 27);
            this.txtUsername.TabIndex = 4;
            this.txtUsername.TextChanged += new System.EventHandler(this.txtUsername_TextChanged);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPassword.Location = new System.Drawing.Point(20, 82);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(59, 15);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Password";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblUsername.Location = new System.Drawing.Point(20, 20);
            this.lblUsername.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(64, 15);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Username";
            // 
            // lblFormLogin
            // 
            this.lblFormLogin.AutoSize = true;
            this.lblFormLogin.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormLogin.ForeColor = System.Drawing.Color.White;
            this.lblFormLogin.Location = new System.Drawing.Point(36, 36);
            this.lblFormLogin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFormLogin.Name = "lblFormLogin";
            this.lblFormLogin.Size = new System.Drawing.Size(69, 15);
            this.lblFormLogin.TabIndex = 1;
            this.lblFormLogin.Text = "Login Admin";
            // 
            // btnMasukTnpaLogin
            // 
            this.btnMasukTnpaLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(92)))));
            this.btnMasukTnpaLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMasukTnpaLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMasukTnpaLogin.ForeColor = System.Drawing.Color.White;
            this.btnMasukTnpaLogin.Location = new System.Drawing.Point(40, 358);
            this.btnMasukTnpaLogin.FlatAppearance.BorderSize = 0;
            this.btnMasukTnpaLogin.Name = "btnMasukTnpaLogin";
            this.btnMasukTnpaLogin.Size = new System.Drawing.Size(320, 42);
            this.btnMasukTnpaLogin.TabIndex = 9;
            this.btnMasukTnpaLogin.Text = "Masuk Mode Kasir (Tanpa Login)";
            this.btnMasukTnpaLogin.UseVisualStyleBackColor = false;
            this.btnMasukTnpaLogin.Click += new System.EventHandler(this.btnMasukTnpaLogin_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::FormLogin.Properties.Resources.download__4_;
            this.pictureBox1.Location = new System.Drawing.Point(400, 40);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(292, 360);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(20)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(732, 440);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnMasukTnpaLogin);
            this.Controls.Add(this.lblFormLogin);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login Admin";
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

