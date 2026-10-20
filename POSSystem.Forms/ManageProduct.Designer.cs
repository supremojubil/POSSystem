namespace POSSystem.Forms {
    partial class ManageProduct {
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
            descriptionTextBox = new TextBox();
            productDTOBindingSource = new BindingSource(components);
            unitOfMeasurecmb = new ComboBox();
            productCategorycmb = new ComboBox();
            retailPriceTextBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            errorProvider1 = new ErrorProvider(components);
            pnlBaseBottom.SuspendLayout();
            pnlBottomButtonHolder.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlInfoText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productDTOBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pnlBaseBottom
            // 
            pnlBaseBottom.Location = new Point(0, 291);
            pnlBaseBottom.Size = new Size(408, 63);
            // 
            // pnlBottomButtonHolder
            // 
            pnlBottomButtonHolder.Location = new Point(168, 3);
            // 
            // pnlInfo
            // 
            pnlInfo.Size = new Size(408, 77);
            // 
            // lblBase
            // 
            lblBase.Size = new Size(408, 3);
            lblBase.TabIndex = 0;
            // 
            // picInfo
            // 
            picInfo.Image = Properties.Resources.products;
            // 
            // lblInfoMessage
            // 
            lblInfoMessage.Text = "Enter product";
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.Size = new Size(98, 15);
            lblInfoTitle.Text = "Manage Product";
            // 
            // descriptionTextBox
            // 
            descriptionTextBox.DataBindings.Add(new Binding("Text", productDTOBindingSource, "Description", true));
            descriptionTextBox.Location = new Point(139, 105);
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.Size = new Size(224, 23);
            descriptionTextBox.TabIndex = 0;
            // 
            // productDTOBindingSource
            // 
            productDTOBindingSource.DataSource = typeof(Domain.Models.ProductDTO);
            // 
            // unitOfMeasurecmb
            // 
            unitOfMeasurecmb.DataBindings.Add(new Binding("Text", productDTOBindingSource, "UnitOfMeasure", true));
            unitOfMeasurecmb.DropDownStyle = ComboBoxStyle.DropDownList;
            unitOfMeasurecmb.FormattingEnabled = true;
            unitOfMeasurecmb.Location = new Point(139, 142);
            unitOfMeasurecmb.Name = "unitOfMeasurecmb";
            unitOfMeasurecmb.Size = new Size(224, 23);
            unitOfMeasurecmb.TabIndex = 1;
            // 
            // productCategorycmb
            // 
            productCategorycmb.DataBindings.Add(new Binding("Text", productDTOBindingSource, "ProductCategory", true));
            productCategorycmb.DropDownStyle = ComboBoxStyle.DropDownList;
            productCategorycmb.FormattingEnabled = true;
            productCategorycmb.Location = new Point(139, 181);
            productCategorycmb.Name = "productCategorycmb";
            productCategorycmb.Size = new Size(224, 23);
            productCategorycmb.TabIndex = 2;
            // 
            // retailPriceTextBox
            // 
            retailPriceTextBox.DataBindings.Add(new Binding("Text", productDTOBindingSource, "RetailPrice", true));
            retailPriceTextBox.Location = new Point(139, 223);
            retailPriceTextBox.Name = "retailPriceTextBox";
            retailPriceTextBox.Size = new Size(169, 23);
            retailPriceTextBox.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 108);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 6;
            label1.Text = "Description:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 150);
            label2.Name = "label2";
            label2.Size = new Size(94, 15);
            label2.TabIndex = 7;
            label2.Text = "Unit of Measure:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 189);
            label3.Name = "label3";
            label3.Size = new Size(103, 15);
            label3.TabIndex = 8;
            label3.Text = "Product Category:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 231);
            label4.Name = "label4";
            label4.Size = new Size(68, 15);
            label4.TabIndex = 9;
            label4.Text = "Retail Price:";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            errorProvider1.DataSource = productDTOBindingSource;
            // 
            // ManageProduct
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(408, 354);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(retailPriceTextBox);
            Controls.Add(productCategorycmb);
            Controls.Add(unitOfMeasurecmb);
            Controls.Add(descriptionTextBox);
            InfoImage = Properties.Resources.products;
            InfoText1 = "Manage Product";
            InfoText2 = "Enter product";
            Name = "ManageProduct";
            Text = "Manage Product";
            Load += ManageProduct_Load;
            Controls.SetChildIndex(pnlBaseBottom, 0);
            Controls.SetChildIndex(pnlInfo, 0);
            Controls.SetChildIndex(descriptionTextBox, 0);
            Controls.SetChildIndex(unitOfMeasurecmb, 0);
            Controls.SetChildIndex(productCategorycmb, 0);
            Controls.SetChildIndex(retailPriceTextBox, 0);
            Controls.SetChildIndex(label1, 0);
            Controls.SetChildIndex(label2, 0);
            Controls.SetChildIndex(label3, 0);
            Controls.SetChildIndex(label4, 0);
            pnlBaseBottom.ResumeLayout(false);
            pnlBottomButtonHolder.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlInfoText.ResumeLayout(false);
            pnlInfoText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).EndInit();
            ((System.ComponentModel.ISupportInitialize)productDTOBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox descriptionTextBox;
        private ComboBox unitOfMeasurecmb;
        private ComboBox productCategorycmb;
        private TextBox retailPriceTextBox;
        private BindingSource productDTOBindingSource;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ErrorProvider errorProvider1;
    }
}