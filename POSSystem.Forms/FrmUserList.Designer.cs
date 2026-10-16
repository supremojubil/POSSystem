namespace POSSystem.Forms {
    partial class FrmUserList {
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
            getUserDTODGV = new DataGridView();
            statusDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            Username = new DataGridViewTextBoxColumn();
            userLevelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dateCreatedDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            createdByDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            getUserDTOBindingSource = new BindingSource(components);
            pnlBaseBottom.SuspendLayout();
            pnlBottomButtonHolder.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlInfoText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)getUserDTODGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)getUserDTOBindingSource).BeginInit();
            SuspendLayout();
            // 
            // pnlBaseToolStrip
            // 
            pnlBaseToolStrip.Location = new Point(0, 148);
            pnlBaseToolStrip.Size = new Size(628, 31);
            // 
            // pnlBaseBottom
            // 
            pnlBaseBottom.Location = new Point(0, 475);
            pnlBaseBottom.Size = new Size(628, 63);
            // 
            // pnlBottomButtonHolder
            // 
            pnlBottomButtonHolder.Location = new Point(388, 3);
            // 
            // pnlInfo
            // 
            pnlInfo.Location = new Point(0, 77);
            pnlInfo.Size = new Size(628, 71);
            // 
            // lblBase
            // 
            lblBase.Size = new Size(628, 3);
            // 
            // picInfo
            // 
            picInfo.Image = Properties.Resources.team;
            // 
            // lblInfoMessage
            // 
            lblInfoMessage.Text = "This is where you can manage user.";
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.Size = new Size(55, 15);
            lblInfoTitle.Text = "User List";
            // 
            // getUserDTODGV
            // 
            getUserDTODGV.AllowUserToAddRows = false;
            getUserDTODGV.AllowUserToDeleteRows = false;
            getUserDTODGV.AutoGenerateColumns = false;
            getUserDTODGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            getUserDTODGV.Columns.AddRange(new DataGridViewColumn[] { statusDataGridViewTextBoxColumn, Username, userLevelDataGridViewTextBoxColumn, dateCreatedDataGridViewTextBoxColumn, createdByDataGridViewTextBoxColumn });
            getUserDTODGV.DataSource = getUserDTOBindingSource;
            getUserDTODGV.Dock = DockStyle.Fill;
            getUserDTODGV.Location = new Point(0, 179);
            getUserDTODGV.Name = "getUserDTODGV";
            getUserDTODGV.ReadOnly = true;
            getUserDTODGV.Size = new Size(628, 296);
            getUserDTODGV.TabIndex = 5;
            // 
            // statusDataGridViewTextBoxColumn
            // 
            statusDataGridViewTextBoxColumn.DataPropertyName = "Status";
            statusDataGridViewTextBoxColumn.HeaderText = "Status";
            statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            statusDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // Username
            // 
            Username.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Username.DataPropertyName = "Username";
            Username.HeaderText = "Username";
            Username.Name = "Username";
            Username.ReadOnly = true;
            // 
            // userLevelDataGridViewTextBoxColumn
            // 
            userLevelDataGridViewTextBoxColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            userLevelDataGridViewTextBoxColumn.DataPropertyName = "UserLevel";
            userLevelDataGridViewTextBoxColumn.HeaderText = "UserLevel";
            userLevelDataGridViewTextBoxColumn.Name = "userLevelDataGridViewTextBoxColumn";
            userLevelDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // dateCreatedDataGridViewTextBoxColumn
            // 
            dateCreatedDataGridViewTextBoxColumn.DataPropertyName = "DateCreated";
            dateCreatedDataGridViewTextBoxColumn.HeaderText = "DateCreated";
            dateCreatedDataGridViewTextBoxColumn.Name = "dateCreatedDataGridViewTextBoxColumn";
            dateCreatedDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // createdByDataGridViewTextBoxColumn
            // 
            createdByDataGridViewTextBoxColumn.DataPropertyName = "CreatedBy";
            createdByDataGridViewTextBoxColumn.HeaderText = "CreatedBy";
            createdByDataGridViewTextBoxColumn.Name = "createdByDataGridViewTextBoxColumn";
            createdByDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // getUserDTOBindingSource
            // 
            getUserDTOBindingSource.DataSource = typeof(Domain.GetModels.GetUserDTO);
            // 
            // FrmUserList
            // 
            AllowView = false;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(628, 538);
            Controls.Add(getUserDTODGV);
            InfoImage = Properties.Resources.team;
            InfoText1 = "User List";
            InfoText2 = "This is where you can manage user.";
            Name = "FrmUserList";
            Text = "FrmUserList";
            Controls.SetChildIndex(pnlInfo, 0);
            Controls.SetChildIndex(pnlBaseBottom, 0);
            Controls.SetChildIndex(pnlBaseToolStrip, 0);
            Controls.SetChildIndex(getUserDTODGV, 0);
            pnlBaseBottom.ResumeLayout(false);
            pnlBottomButtonHolder.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlInfoText.ResumeLayout(false);
            pnlInfoText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).EndInit();
            ((System.ComponentModel.ISupportInitialize)getUserDTODGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)getUserDTOBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView getUserDTODGV;
        private DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn userLevelDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateCreatedDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn createdByDataGridViewTextBoxColumn;
        private BindingSource getUserDTOBindingSource;
    }
}