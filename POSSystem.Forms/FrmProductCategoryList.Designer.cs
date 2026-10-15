namespace POSSystem.Forms {
    partial class FrmProductCategoryList {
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
            getProductCategoryDTODGV = new DataGridView();
            ProductCategory = new DataGridViewTextBoxColumn();
            getProductCategoryDTOBindingSource = new BindingSource(components);
            pnlBaseBottom.SuspendLayout();
            pnlBottomButtonHolder.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlInfoText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)getProductCategoryDTODGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)getProductCategoryDTOBindingSource).BeginInit();
            SuspendLayout();
            // 
            // pnlBaseToolStrip
            // 
            pnlBaseToolStrip.Size = new Size(482, 31);
            // 
            // pnlBaseBottom
            // 
            pnlBaseBottom.Location = new Point(0, 443);
            pnlBaseBottom.Size = new Size(482, 63);
            // 
            // pnlBottomButtonHolder
            // 
            pnlBottomButtonHolder.Location = new Point(242, 3);
            // 
            // pnlInfo
            // 
            pnlInfo.Size = new Size(482, 77);
            // 
            // lblBase
            // 
            lblBase.Size = new Size(482, 3);
            // 
            // picInfo
            // 
            picInfo.Image = Properties.Resources.product_management;
            // 
            // lblInfoMessage
            // 
            lblInfoMessage.Text = "This is where you can manage product category.";
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.Size = new Size(104, 15);
            lblInfoTitle.Text = "Product Category";
            // 
            // getProductCategoryDTODGV
            // 
            getProductCategoryDTODGV.AutoGenerateColumns = false;
            getProductCategoryDTODGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            getProductCategoryDTODGV.Columns.AddRange(new DataGridViewColumn[] { ProductCategory });
            getProductCategoryDTODGV.DataSource = getProductCategoryDTOBindingSource;
            getProductCategoryDTODGV.Dock = DockStyle.Fill;
            getProductCategoryDTODGV.Location = new Point(0, 108);
            getProductCategoryDTODGV.Name = "getProductCategoryDTODGV";
            getProductCategoryDTODGV.Size = new Size(482, 335);
            getProductCategoryDTODGV.TabIndex = 4;
            // 
            // ProductCategory
            // 
            ProductCategory.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ProductCategory.DataPropertyName = "ProductCategory";
            ProductCategory.HeaderText = "ProductCategory";
            ProductCategory.Name = "ProductCategory";
            // 
            // getProductCategoryDTOBindingSource
            // 
            getProductCategoryDTOBindingSource.DataSource = typeof(Domain.GetModels.GetProductCategoryDTO);
            // 
            // FrmProductCategoryList
            // 
            AllowRefresh = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 506);
            Controls.Add(getProductCategoryDTODGV);
            InfoImage = Properties.Resources.product_management;
            InfoText1 = "Product Category";
            InfoText2 = "This is where you can manage product category.";
            Name = "FrmProductCategoryList";
            Text = "Product Category List";
            Controls.SetChildIndex(pnlBaseBottom, 0);
            Controls.SetChildIndex(pnlInfo, 0);
            Controls.SetChildIndex(pnlBaseToolStrip, 0);
            Controls.SetChildIndex(getProductCategoryDTODGV, 0);
            pnlBaseBottom.ResumeLayout(false);
            pnlBottomButtonHolder.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlInfoText.ResumeLayout(false);
            pnlInfoText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).EndInit();
            ((System.ComponentModel.ISupportInitialize)getProductCategoryDTODGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)getProductCategoryDTOBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView getProductCategoryDTODGV;
        private BindingSource getProductCategoryDTOBindingSource;
        private DataGridViewTextBoxColumn ProductCategory;
    }
}