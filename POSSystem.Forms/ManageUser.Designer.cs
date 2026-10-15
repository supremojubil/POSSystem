namespace POSSystem.Forms {
    partial class ManageUser {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlUserInfo;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.Label lblUserLevel;

        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;

        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.ComboBox cmbUserLevel;

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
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
            pnlUserInfo = new Panel();
            lblUsername = new Label();
            txtUsername = new TextBox();
            userDTOBindingSource = new BindingSource(components);
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            chkShowPassword = new CheckBox();
            lblUserLevel = new Label();
            cmbUserLevel = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            errorProvider1 = new ErrorProvider(components);
            pnlBaseBottom.SuspendLayout();
            pnlBottomButtonHolder.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlInfoText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).BeginInit();
            pnlUserInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)userDTOBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pnlBaseBottom
            // 
            pnlBaseBottom.Location = new Point(0, 337);
            pnlBaseBottom.Size = new Size(505, 63);
            // 
            // pnlBottomButtonHolder
            // 
            pnlBottomButtonHolder.Location = new Point(265, 3);
            // 
            // pnlInfo
            // 
            pnlInfo.Size = new Size(505, 69);
            // 
            // lblBase
            // 
            lblBase.Size = new Size(505, 3);
            // 
            // picInfo
            // 
            picInfo.Image = Properties.Resources.add_user;
            // 
            // lblInfoMessage
            // 
            lblInfoMessage.Text = "User Management";
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.Size = new Size(116, 15);
            lblInfoTitle.Text = "Create User Acount";
            // 
            // pnlUserInfo
            // 
            pnlUserInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlUserInfo.Controls.Add(lblUsername);
            pnlUserInfo.Controls.Add(txtUsername);
            pnlUserInfo.Controls.Add(lblPassword);
            pnlUserInfo.Controls.Add(txtPassword);
            pnlUserInfo.Controls.Add(lblConfirmPassword);
            pnlUserInfo.Controls.Add(txtConfirmPassword);
            pnlUserInfo.Controls.Add(chkShowPassword);
            pnlUserInfo.Controls.Add(lblUserLevel);
            pnlUserInfo.Controls.Add(cmbUserLevel);
            pnlUserInfo.Location = new Point(20, 82);
            pnlUserInfo.Name = "pnlUserInfo";
            pnlUserInfo.Size = new Size(465, 237);
            pnlUserInfo.TabIndex = 0;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(20, 20);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(60, 15);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.DataBindings.Add(new Binding("Text", userDTOBindingSource, "Username", true));
            txtUsername.Location = new Point(165, 17);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(260, 23);
            txtUsername.TabIndex = 0;
            // 
            // userDTOBindingSource
            // 
            userDTOBindingSource.DataSource = typeof(Domain.Models.UserDTO);
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(20, 65);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(57, 15);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.DataBindings.Add(new Binding("Text", userDTOBindingSource, "Password", true));
            txtPassword.Location = new Point(165, 62);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(260, 23);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Location = new Point(20, 110);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(104, 15);
            lblConfirmPassword.TabIndex = 2;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.DataBindings.Add(new Binding("Text", userDTOBindingSource, "RetypePassword", true));
            txtConfirmPassword.Location = new Point(165, 107);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(260, 23);
            txtConfirmPassword.TabIndex = 2;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(165, 140);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(108, 19);
            chkShowPassword.TabIndex = 3;
            chkShowPassword.Text = "Show password";
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // lblUserLevel
            // 
            lblUserLevel.AutoSize = true;
            lblUserLevel.Location = new Point(20, 180);
            lblUserLevel.Name = "lblUserLevel";
            lblUserLevel.Size = new Size(60, 15);
            lblUserLevel.TabIndex = 4;
            lblUserLevel.Text = "User Level";
            // 
            // cmbUserLevel
            // 
            cmbUserLevel.DataBindings.Add(new Binding("SelectedValue", userDTOBindingSource, "UserLevel", true));
            cmbUserLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUserLevel.FormattingEnabled = true;
            cmbUserLevel.Items.AddRange(new object[] { "Administrator", "Cashier" });
            cmbUserLevel.Location = new Point(165, 177);
            cmbUserLevel.Name = "cmbUserLevel";
            cmbUserLevel.Size = new Size(260, 23);
            cmbUserLevel.TabIndex = 4;
            cmbUserLevel.SelectedIndexChanged += cmbUserLevel_SelectedIndexChanged;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(285, 375);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(95, 32);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(390, 375);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 32);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            errorProvider1.DataSource = userDTOBindingSource;
            // 
            // ManageUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(505, 400);
            Controls.Add(pnlUserInfo);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            InfoImage = Properties.Resources.add_user;
            InfoText1 = "Create User Acount";
            InfoText2 = "User Management";
            Name = "ManageUser";
            Text = "Manage User";
            UseTwoSaveButtons = false;
            Load += ManageUser_Load;
            Controls.SetChildIndex(btnCancel, 0);
            Controls.SetChildIndex(btnSave, 0);
            Controls.SetChildIndex(pnlUserInfo, 0);
            Controls.SetChildIndex(pnlBaseBottom, 0);
            Controls.SetChildIndex(pnlInfo, 0);
            pnlBaseBottom.ResumeLayout(false);
            pnlBottomButtonHolder.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlInfoText.ResumeLayout(false);
            pnlInfoText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).EndInit();
            pnlUserInfo.ResumeLayout(false);
            pnlUserInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)userDTOBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private BindingSource userDTOBindingSource;
        private ErrorProvider errorProvider1;
    }
}