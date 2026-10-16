namespace POSSystem.Forms {
    partial class FrmWarehouseList {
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
            getWarehouseListDTODGV = new DataGridView();
            WarehouseCode = new DataGridViewTextBoxColumn();
            getWarehouseListDTOBindingSource = new BindingSource(components);
            pnlBaseBottom.SuspendLayout();
            pnlBottomButtonHolder.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlInfoText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)getWarehouseListDTODGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)getWarehouseListDTOBindingSource).BeginInit();
            SuspendLayout();
            // 
            // pnlBaseToolStrip
            // 
            pnlBaseToolStrip.Size = new Size(402, 31);
            // 
            // pnlBaseBottom
            // 
            pnlBaseBottom.Location = new Point(0, 366);
            pnlBaseBottom.Size = new Size(402, 63);
            // 
            // pnlBottomButtonHolder
            // 
            pnlBottomButtonHolder.Location = new Point(162, 3);
            // 
            // pnlInfo
            // 
            pnlInfo.Size = new Size(402, 77);
            // 
            // lblBase
            // 
            lblBase.Size = new Size(402, 3);
            // 
            // picInfo
            // 
            picInfo.Image = Properties.Resources.warehouse;
            // 
            // lblInfoMessage
            // 
            lblInfoMessage.Text = "This is where you can manage warehouse.";
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.Size = new Size(92, 15);
            lblInfoTitle.Text = "Warehouse List";
            // 
            // getWarehouseListDTODGV
            // 
            getWarehouseListDTODGV.AllowUserToAddRows = false;
            getWarehouseListDTODGV.AllowUserToDeleteRows = false;
            getWarehouseListDTODGV.AutoGenerateColumns = false;
            getWarehouseListDTODGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            getWarehouseListDTODGV.Columns.AddRange(new DataGridViewColumn[] { WarehouseCode });
            getWarehouseListDTODGV.DataSource = getWarehouseListDTOBindingSource;
            getWarehouseListDTODGV.Dock = DockStyle.Fill;
            getWarehouseListDTODGV.Location = new Point(0, 108);
            getWarehouseListDTODGV.Name = "getWarehouseListDTODGV";
            getWarehouseListDTODGV.ReadOnly = true;
            getWarehouseListDTODGV.Size = new Size(402, 258);
            getWarehouseListDTODGV.TabIndex = 4;
            // 
            // WarehouseCode
            // 
            WarehouseCode.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            WarehouseCode.DataPropertyName = "WarehouseCode";
            WarehouseCode.HeaderText = "WarehouseCode";
            WarehouseCode.Name = "WarehouseCode";
            WarehouseCode.ReadOnly = true;
            // 
            // getWarehouseListDTOBindingSource
            // 
            getWarehouseListDTOBindingSource.DataSource = typeof(Domain.GetModels.GetWarehouseListDTO);
            // 
            // FrmWarehouseList
            // 
            AllowEdit = false;
            AllowView = false;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 429);
            Controls.Add(getWarehouseListDTODGV);
            InfoImage = Properties.Resources.warehouse;
            InfoText1 = "Warehouse List";
            InfoText2 = "This is where you can manage warehouse.";
            Name = "FrmWarehouseList";
            Text = "Warehouse List";
            Controls.SetChildIndex(pnlBaseBottom, 0);
            Controls.SetChildIndex(pnlInfo, 0);
            Controls.SetChildIndex(pnlBaseToolStrip, 0);
            Controls.SetChildIndex(getWarehouseListDTODGV, 0);
            pnlBaseBottom.ResumeLayout(false);
            pnlBottomButtonHolder.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlInfoText.ResumeLayout(false);
            pnlInfoText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).EndInit();
            ((System.ComponentModel.ISupportInitialize)getWarehouseListDTODGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)getWarehouseListDTOBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView getWarehouseListDTODGV;
        private DataGridViewTextBoxColumn WarehouseCode;
        private BindingSource getWarehouseListDTOBindingSource;
    }
}