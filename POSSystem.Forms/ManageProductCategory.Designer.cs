namespace POSSystem.Forms {
    partial class ManageProductCategory {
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
            txtBoxProductCategory = new TextBox();
            productCategoryDTOBindingSource = new BindingSource(components);
            label1 = new Label();
            errorProvider1 = new ErrorProvider(components);
            pnlBaseBottom.SuspendLayout();
            pnlBottomButtonHolder.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlInfoText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productCategoryDTOBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pnlBaseBottom
            // 
            pnlBaseBottom.Location = new Point(0, 181);
            pnlBaseBottom.Size = new Size(431, 63);
            // 
            // pnlBottomButtonHolder
            // 
            pnlBottomButtonHolder.Location = new Point(191, 3);
            // 
            // pnlInfo
            // 
            pnlInfo.Size = new Size(431, 77);
            // 
            // lblBase
            // 
            lblBase.Size = new Size(431, 3);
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
            // txtBoxProductCategory
            // 
            txtBoxProductCategory.DataBindings.Add(new Binding("Text", productCategoryDTOBindingSource, "ProductCategory", true));
            txtBoxProductCategory.Location = new Point(138, 109);
            txtBoxProductCategory.Name = "txtBoxProductCategory";
            txtBoxProductCategory.Size = new Size(259, 23);
            txtBoxProductCategory.TabIndex = 2;
            // 
            // productCategoryDTOBindingSource
            // 
            productCategoryDTOBindingSource.DataSource = typeof(Domain.Models.ProductCategoryDTO);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 113);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 3;
            label1.Text = "Product Category:";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            errorProvider1.DataSource = productCategoryDTOBindingSource;
            // 
            // ManageProductCategory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(431, 244);
            Controls.Add(label1);
            Controls.Add(txtBoxProductCategory);
            InfoImage = Properties.Resources.product_management;
            InfoText1 = "Product Category";
            InfoText2 = "This is where you can manage product category.";
            Name = "ManageProductCategory";
            Text = "Manage Product Category";
            Load += ManageProductCategory_Load;
            Controls.SetChildIndex(pnlBaseBottom, 0);
            Controls.SetChildIndex(pnlInfo, 0);
            Controls.SetChildIndex(txtBoxProductCategory, 0);
            Controls.SetChildIndex(label1, 0);
            pnlBaseBottom.ResumeLayout(false);
            pnlBottomButtonHolder.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlInfoText.ResumeLayout(false);
            pnlInfoText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).EndInit();
            ((System.ComponentModel.ISupportInitialize)productCategoryDTOBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBoxProductCategory;
        private Label label1;
        private ErrorProvider errorProvider1;
        private BindingSource productCategoryDTOBindingSource;
    }
}