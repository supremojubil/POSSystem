namespace POSSystem.Forms {
    partial class FrmProductList {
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            getProductDTODGV = new DataGridView();
            productCodeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            descriptionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            unitOfMeasureDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            productCategoryDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            retailPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            aveCostDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            statusDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dateCreatedDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            createdByDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dateUpdatedDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            updatedByDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dateCancelledDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            cancelledByDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            cancelRemarksDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            getProductDTOBindingSource = new BindingSource(components);
            pnlBaseBottom.SuspendLayout();
            pnlBottomButtonHolder.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlInfoText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)getProductDTODGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)getProductDTOBindingSource).BeginInit();
            SuspendLayout();
            // 
            // pnlBaseToolStrip
            // 
            pnlBaseToolStrip.Size = new Size(938, 31);
            // 
            // pnlBaseBottom
            // 
            pnlBaseBottom.Location = new Point(0, 616);
            pnlBaseBottom.Size = new Size(938, 63);
            // 
            // pnlBottomButtonHolder
            // 
            pnlBottomButtonHolder.Location = new Point(698, 3);
            // 
            // pnlInfo
            // 
            pnlInfo.Location = new Point(0, 77);
            pnlInfo.Size = new Size(938, 77);
            // 
            // lblBase
            // 
            lblBase.Size = new Size(938, 3);
            // 
            // pnlInfoText
            // 
            pnlInfoText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlInfoText.Size = new Size(3691, 63);
            // 
            // picInfo
            // 
            picInfo.Image = Properties.Resources.products;
            // 
            // lblInfoMessage
            // 
            lblInfoMessage.Size = new Size(3691, 48);
            lblInfoMessage.Text = "This is where you can manage product.";
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.Size = new Size(73, 15);
            lblInfoTitle.Text = "Product List";
            // 
            // getProductDTODGV
            // 
            getProductDTODGV.AllowUserToAddRows = false;
            getProductDTODGV.AllowUserToDeleteRows = false;
            getProductDTODGV.AutoGenerateColumns = false;
            getProductDTODGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            getProductDTODGV.Columns.AddRange(new DataGridViewColumn[] { productCodeDataGridViewTextBoxColumn, descriptionDataGridViewTextBoxColumn, unitOfMeasureDataGridViewTextBoxColumn, productCategoryDataGridViewTextBoxColumn, retailPriceDataGridViewTextBoxColumn, aveCostDataGridViewTextBoxColumn, statusDataGridViewTextBoxColumn, dateCreatedDataGridViewTextBoxColumn, createdByDataGridViewTextBoxColumn, dateUpdatedDataGridViewTextBoxColumn, updatedByDataGridViewTextBoxColumn, dateCancelledDataGridViewTextBoxColumn, cancelledByDataGridViewTextBoxColumn, cancelRemarksDataGridViewTextBoxColumn });
            getProductDTODGV.DataSource = getProductDTOBindingSource;
            getProductDTODGV.Dock = DockStyle.Fill;
            getProductDTODGV.Location = new Point(0, 185);
            getProductDTODGV.Name = "getProductDTODGV";
            getProductDTODGV.ReadOnly = true;
            getProductDTODGV.Size = new Size(938, 431);
            getProductDTODGV.TabIndex = 4;
            // 
            // productCodeDataGridViewTextBoxColumn
            // 
            productCodeDataGridViewTextBoxColumn.DataPropertyName = "ProductCode";
            productCodeDataGridViewTextBoxColumn.HeaderText = "ProductCode";
            productCodeDataGridViewTextBoxColumn.Name = "productCodeDataGridViewTextBoxColumn";
            productCodeDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // descriptionDataGridViewTextBoxColumn
            // 
            descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
            descriptionDataGridViewTextBoxColumn.HeaderText = "Description";
            descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
            descriptionDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // unitOfMeasureDataGridViewTextBoxColumn
            // 
            unitOfMeasureDataGridViewTextBoxColumn.DataPropertyName = "UnitOfMeasure";
            unitOfMeasureDataGridViewTextBoxColumn.HeaderText = "UnitOfMeasure";
            unitOfMeasureDataGridViewTextBoxColumn.Name = "unitOfMeasureDataGridViewTextBoxColumn";
            unitOfMeasureDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // productCategoryDataGridViewTextBoxColumn
            // 
            productCategoryDataGridViewTextBoxColumn.DataPropertyName = "ProductCategory";
            productCategoryDataGridViewTextBoxColumn.HeaderText = "ProductCategory";
            productCategoryDataGridViewTextBoxColumn.Name = "productCategoryDataGridViewTextBoxColumn";
            productCategoryDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // retailPriceDataGridViewTextBoxColumn
            // 
            retailPriceDataGridViewTextBoxColumn.DataPropertyName = "RetailPrice";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N2";
            dataGridViewCellStyle1.NullValue = null;
            retailPriceDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            retailPriceDataGridViewTextBoxColumn.HeaderText = "RetailPrice";
            retailPriceDataGridViewTextBoxColumn.Name = "retailPriceDataGridViewTextBoxColumn";
            retailPriceDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // aveCostDataGridViewTextBoxColumn
            // 
            aveCostDataGridViewTextBoxColumn.DataPropertyName = "AveCost";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N2";
            dataGridViewCellStyle2.NullValue = null;
            aveCostDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            aveCostDataGridViewTextBoxColumn.HeaderText = "AveCost";
            aveCostDataGridViewTextBoxColumn.Name = "aveCostDataGridViewTextBoxColumn";
            aveCostDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // statusDataGridViewTextBoxColumn
            // 
            statusDataGridViewTextBoxColumn.DataPropertyName = "Status";
            statusDataGridViewTextBoxColumn.HeaderText = "Status";
            statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            statusDataGridViewTextBoxColumn.ReadOnly = true;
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
            // dateUpdatedDataGridViewTextBoxColumn
            // 
            dateUpdatedDataGridViewTextBoxColumn.DataPropertyName = "DateUpdated";
            dateUpdatedDataGridViewTextBoxColumn.HeaderText = "DateUpdated";
            dateUpdatedDataGridViewTextBoxColumn.Name = "dateUpdatedDataGridViewTextBoxColumn";
            dateUpdatedDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // updatedByDataGridViewTextBoxColumn
            // 
            updatedByDataGridViewTextBoxColumn.DataPropertyName = "UpdatedBy";
            updatedByDataGridViewTextBoxColumn.HeaderText = "UpdatedBy";
            updatedByDataGridViewTextBoxColumn.Name = "updatedByDataGridViewTextBoxColumn";
            updatedByDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // dateCancelledDataGridViewTextBoxColumn
            // 
            dateCancelledDataGridViewTextBoxColumn.DataPropertyName = "DateCancelled";
            dateCancelledDataGridViewTextBoxColumn.HeaderText = "DateCancelled";
            dateCancelledDataGridViewTextBoxColumn.Name = "dateCancelledDataGridViewTextBoxColumn";
            dateCancelledDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // cancelledByDataGridViewTextBoxColumn
            // 
            cancelledByDataGridViewTextBoxColumn.DataPropertyName = "CancelledBy";
            cancelledByDataGridViewTextBoxColumn.HeaderText = "CancelledBy";
            cancelledByDataGridViewTextBoxColumn.Name = "cancelledByDataGridViewTextBoxColumn";
            cancelledByDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // cancelRemarksDataGridViewTextBoxColumn
            // 
            cancelRemarksDataGridViewTextBoxColumn.DataPropertyName = "CancelRemarks";
            cancelRemarksDataGridViewTextBoxColumn.HeaderText = "CancelRemarks";
            cancelRemarksDataGridViewTextBoxColumn.Name = "cancelRemarksDataGridViewTextBoxColumn";
            cancelRemarksDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // getProductDTOBindingSource
            // 
            getProductDTOBindingSource.DataSource = typeof(Domain.GetModels.GetProductDTO);
            // 
            // FrmProductList
            // 
            AllowView = false;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(938, 679);
            Controls.Add(getProductDTODGV);
            InfoImage = Properties.Resources.products;
            InfoText1 = "Product List";
            InfoText2 = "This is where you can manage product.";
            Name = "FrmProductList";
            Text = "Product List";
            Controls.SetChildIndex(pnlBaseBottom, 0);
            Controls.SetChildIndex(pnlInfo, 0);
            Controls.SetChildIndex(pnlBaseToolStrip, 0);
            Controls.SetChildIndex(getProductDTODGV, 0);
            pnlBaseBottom.ResumeLayout(false);
            pnlBottomButtonHolder.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlInfoText.ResumeLayout(false);
            pnlInfoText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).EndInit();
            ((System.ComponentModel.ISupportInitialize)getProductDTODGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)getProductDTOBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView getProductDTODGV;
        private BindingSource getProductDTOBindingSource;
        private DataGridViewTextBoxColumn productCodeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn unitOfMeasureDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn productCategoryDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn retailPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn aveCostDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateCreatedDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn createdByDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateUpdatedDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn updatedByDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateCancelledDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn cancelledByDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn cancelRemarksDataGridViewTextBoxColumn;
    }
}