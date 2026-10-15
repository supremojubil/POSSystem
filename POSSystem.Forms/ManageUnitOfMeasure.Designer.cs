namespace POSSystem.Forms {
    partial class ManageUnitOfMeasure {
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
            txtUnitOfMeasure = new TextBox();
            unitOfMeasureDTOBindingSource = new BindingSource(components);
            label1 = new Label();
            errorProvider1 = new ErrorProvider(components);
            pnlBaseBottom.SuspendLayout();
            pnlBottomButtonHolder.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlInfoText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)unitOfMeasureDTOBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pnlBaseBottom
            // 
            pnlBaseBottom.Location = new Point(0, 166);
            pnlBaseBottom.Size = new Size(460, 63);
            // 
            // pnlBottomButtonHolder
            // 
            pnlBottomButtonHolder.Location = new Point(220, 3);
            // 
            // pnlInfo
            // 
            pnlInfo.Size = new Size(460, 77);
            // 
            // lblBase
            // 
            lblBase.Size = new Size(460, 3);
            lblBase.TabIndex = 0;
            // 
            // picInfo
            // 
            picInfo.Image = Properties.Resources.ruler;
            // 
            // lblInfoMessage
            // 
            lblInfoMessage.Text = "This is where you can manage unit.";
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.Size = new Size(99, 15);
            lblInfoTitle.Text = "Unit Of Measure";
            // 
            // txtUnitOfMeasure
            // 
            txtUnitOfMeasure.DataBindings.Add(new Binding("Text", unitOfMeasureDTOBindingSource, "UnitOfMeasure", true));
            txtUnitOfMeasure.Location = new Point(115, 111);
            txtUnitOfMeasure.Name = "txtUnitOfMeasure";
            txtUnitOfMeasure.Size = new Size(317, 23);
            txtUnitOfMeasure.TabIndex = 0;
            // 
            // unitOfMeasureDTOBindingSource
            // 
            unitOfMeasureDTOBindingSource.DataSource = typeof(Domain.Models.UnitOfMeasureDTO);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 114);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 3;
            label1.Text = "Unit Of Measure:";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // ManageUnitOfMeasure
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 229);
            Controls.Add(label1);
            Controls.Add(txtUnitOfMeasure);
            InfoImage = Properties.Resources.ruler;
            InfoText1 = "Unit Of Measure";
            InfoText2 = "This is where you can manage unit.";
            Name = "ManageUnitOfMeasure";
            Text = "Unit Of Measure";
            Load += ManageUnitOfMeasure_Load;
            Controls.SetChildIndex(pnlBaseBottom, 0);
            Controls.SetChildIndex(pnlInfo, 0);
            Controls.SetChildIndex(txtUnitOfMeasure, 0);
            Controls.SetChildIndex(label1, 0);
            pnlBaseBottom.ResumeLayout(false);
            pnlBottomButtonHolder.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlInfoText.ResumeLayout(false);
            pnlInfoText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).EndInit();
            ((System.ComponentModel.ISupportInitialize)unitOfMeasureDTOBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUnitOfMeasure;
        private Label label1;
        private ErrorProvider errorProvider1;
        private BindingSource unitOfMeasureDTOBindingSource;
    }
}