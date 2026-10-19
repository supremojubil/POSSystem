namespace POSSystem.Forms {
    partial class ManageWarehouseList {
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
            warehouseListTxtBox = new TextBox();
            warehouseListDTOBindingSource = new BindingSource(components);
            label1 = new Label();
            errorProvider1 = new ErrorProvider(components);
            pnlBaseBottom.SuspendLayout();
            pnlBottomButtonHolder.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlInfoText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)warehouseListDTOBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pnlBaseBottom
            // 
            pnlBaseBottom.Location = new Point(0, 200);
            pnlBaseBottom.Size = new Size(495, 63);
            // 
            // pnlBottomButtonHolder
            // 
            pnlBottomButtonHolder.Location = new Point(255, 3);
            // 
            // pnlInfo
            // 
            pnlInfo.Size = new Size(495, 77);
            // 
            // lblBase
            // 
            lblBase.Size = new Size(495, 3);
            lblBase.TabIndex = 0;
            // 
            // picInfo
            // 
            picInfo.Image = Properties.Resources.warehouse;
            // 
            // lblInfoMessage
            // 
            lblInfoMessage.Text = "This is where you can manage warehouse list.";
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.Size = new Size(92, 15);
            lblInfoTitle.Text = "Warehouse List";
            // 
            // warehouseListTxtBox
            // 
            warehouseListTxtBox.DataBindings.Add(new Binding("Text", warehouseListDTOBindingSource, "WarehouseCode", true));
            warehouseListTxtBox.Location = new Point(106, 116);
            warehouseListTxtBox.Name = "warehouseListTxtBox";
            warehouseListTxtBox.Size = new Size(317, 23);
            warehouseListTxtBox.TabIndex = 0;
            // 
            // warehouseListDTOBindingSource
            // 
            warehouseListDTOBindingSource.DataSource = typeof(Domain.Models.WarehouseListDTO);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 121);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 3;
            label1.Text = "Warehouse:";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            errorProvider1.DataSource = warehouseListDTOBindingSource;
            // 
            // ManageWarehouseList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(495, 263);
            Controls.Add(label1);
            Controls.Add(warehouseListTxtBox);
            InfoImage = Properties.Resources.warehouse;
            InfoText1 = "Warehouse List";
            InfoText2 = "This is where you can manage warehouse list.";
            Name = "ManageWarehouseList";
            Text = "ManageWarehouseList";
            Load += ManageWarehouseList_Load;
            Controls.SetChildIndex(pnlBaseBottom, 0);
            Controls.SetChildIndex(pnlInfo, 0);
            Controls.SetChildIndex(warehouseListTxtBox, 0);
            Controls.SetChildIndex(label1, 0);
            pnlBaseBottom.ResumeLayout(false);
            pnlBottomButtonHolder.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlInfoText.ResumeLayout(false);
            pnlInfoText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).EndInit();
            ((System.ComponentModel.ISupportInitialize)warehouseListDTOBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox warehouseListTxtBox;
        private Label label1;
        private ErrorProvider errorProvider1;
        private BindingSource warehouseListDTOBindingSource;
    }
}