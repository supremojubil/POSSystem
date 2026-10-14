namespace POSSystem.Forms {
    partial class FrmUserLogin {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            components = new System.ComponentModel.Container();
            pnlLogin = new Panel();
            lnkConnectionSettings = new LinkLabel();
            btnCancel = new Button();
            btnLogin = new Button();
            chkRememberMe = new CheckBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblSubtitle = new Label();
            lblLogo = new Label();
            logInDTOBindingSource = new BindingSource(components);
            pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logInDTOBindingSource).BeginInit();
            SuspendLayout();
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.White;
            pnlLogin.Controls.Add(lnkConnectionSettings);
            pnlLogin.Controls.Add(btnCancel);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(chkRememberMe);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(txtUsername);
            pnlLogin.Controls.Add(lblUsername);
            pnlLogin.Controls.Add(lblSubtitle);
            pnlLogin.Controls.Add(lblLogo);
            pnlLogin.Location = new Point(50, 43);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(400, 470);
            pnlLogin.TabIndex = 1;
            // 
            // lnkConnectionSettings
            // 
            lnkConnectionSettings.AutoSize = true;
            lnkConnectionSettings.Location = new Point(222, 289);
            lnkConnectionSettings.Name = "lnkConnectionSettings";
            lnkConnectionSettings.Size = new Size(114, 15);
            lnkConnectionSettings.TabIndex = 9;
            lnkConnectionSettings.TabStop = true;
            lnkConnectionSettings.Text = "Connection Settings";
            lnkConnectionSettings.LinkClicked += lnkConnectionSettings_LinkClicked;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F);
            btnCancel.ForeColor = Color.FromArgb(107, 114, 128);
            btnCancel.Location = new Point(40, 375);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(320, 38);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "CANCEL";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(40, 325);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(320, 42);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // chkRememberMe
            // 
            chkRememberMe.AutoSize = true;
            chkRememberMe.Font = new Font("Segoe UI", 9F);
            chkRememberMe.ForeColor = Color.FromArgb(75, 85, 99);
            chkRememberMe.Location = new Point(40, 285);
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.Size = new Size(104, 19);
            chkRememberMe.TabIndex = 6;
            chkRememberMe.Text = "Remember me";
            chkRememberMe.UseVisualStyleBackColor = true;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.DataBindings.Add(new Binding("Text", logInDTOBindingSource, "Password", true));
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(40, 235);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(320, 25);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(55, 65, 81);
            lblPassword.Location = new Point(40, 210);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(59, 15);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.DataBindings.Add(new Binding("Text", logInDTOBindingSource, "Username", true));
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(40, 160);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(320, 25);
            txtUsername.TabIndex = 3;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(55, 65, 81);
            lblUsername.Location = new Point(40, 135);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(64, 15);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitle.Location = new Point(30, 80);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(340, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Point of Sale System";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(37, 99, 235);
            lblLogo.Location = new Point(30, 35);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(340, 45);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "POS SYSTEM";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logInDTOBindingSource
            // 
            logInDTOBindingSource.DataSource = typeof(Domain.Models.LogInDTO);
            // 
            // FrmUserLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 600);
            Controls.Add(pnlLogin);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmUserLogin";
            Text = "POS System - Login";
            Load += FrmUserLogin_Load;
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)logInDTOBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLogin;
        private LinkLabel lnkConnectionSettings;
        private Button btnCancel;
        private Button btnLogin;
        private CheckBox chkRememberMe;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtUsername;
        private Label lblUsername;
        private Label lblSubtitle;
        private Label lblLogo;
        private BindingSource logInDTOBindingSource;
    }
}