namespace POSSystem.Forms {
    partial class FrmUnitOfMeasureList {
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
            unitOfMeasureDTODataGridView = new DataGridView();
            UnitOfMeasure = new DataGridViewTextBoxColumn();
            unitOfMeasureDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            isValidDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            unitOfMeasureDTOBindingSource = new BindingSource(components);
            pnlBaseBottom.SuspendLayout();
            pnlBottomButtonHolder.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlInfoText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)unitOfMeasureDTODataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)unitOfMeasureDTOBindingSource).BeginInit();
            SuspendLayout();
            // 
            // pnlBaseToolStrip
            // 
            pnlBaseToolStrip.Size = new Size(487, 31);
            // 
            // pnlBaseBottom
            // 
            pnlBaseBottom.Location = new Point(0, 478);
            pnlBaseBottom.Size = new Size(487, 63);
            // 
            // pnlBottomButtonHolder
            // 
            pnlBottomButtonHolder.Location = new Point(247, 3);
            // 
            // pnlInfo
            // 
            pnlInfo.Size = new Size(487, 77);
            // 
            // lblBase
            // 
            lblBase.Size = new Size(487, 3);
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
            lblInfoTitle.Size = new Size(97, 15);
            lblInfoTitle.Text = "Unit of Measure";
            // 
            // unitOfMeasureDTODataGridView
            // 
            unitOfMeasureDTODataGridView.AutoGenerateColumns = false;
            unitOfMeasureDTODataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            unitOfMeasureDTODataGridView.Columns.AddRange(new DataGridViewColumn[] { UnitOfMeasure, unitOfMeasureDataGridViewTextBoxColumn, isValidDataGridViewCheckBoxColumn });
            unitOfMeasureDTODataGridView.DataSource = unitOfMeasureDTOBindingSource;
            unitOfMeasureDTODataGridView.Dock = DockStyle.Fill;
            unitOfMeasureDTODataGridView.Location = new Point(0, 108);
            unitOfMeasureDTODataGridView.Name = "unitOfMeasureDTODataGridView";
            unitOfMeasureDTODataGridView.Size = new Size(487, 370);
            unitOfMeasureDTODataGridView.TabIndex = 4;
            // 
            // UnitOfMeasure
            // 
            UnitOfMeasure.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            UnitOfMeasure.DataPropertyName = "UnitOfMeasure";
            UnitOfMeasure.HeaderText = "UnitOfMeasure";
            UnitOfMeasure.Name = "UnitOfMeasure";
            // 
            // unitOfMeasureDataGridViewTextBoxColumn
            // 
            unitOfMeasureDataGridViewTextBoxColumn.DataPropertyName = "UnitOfMeasure";
            unitOfMeasureDataGridViewTextBoxColumn.HeaderText = "UnitOfMeasure";
            unitOfMeasureDataGridViewTextBoxColumn.Name = "unitOfMeasureDataGridViewTextBoxColumn";
            // 
            // isValidDataGridViewCheckBoxColumn
            // 
            isValidDataGridViewCheckBoxColumn.DataPropertyName = "IsValid";
            isValidDataGridViewCheckBoxColumn.HeaderText = "IsValid";
            isValidDataGridViewCheckBoxColumn.Name = "isValidDataGridViewCheckBoxColumn";
            isValidDataGridViewCheckBoxColumn.ReadOnly = true;
            // 
            // unitOfMeasureDTOBindingSource
            // 
            unitOfMeasureDTOBindingSource.DataSource = typeof(Domain.Models.UnitOfMeasureDTO);
            // 
            // FrmUnitOfMeasureList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 541);
            Controls.Add(unitOfMeasureDTODataGridView);
            InfoImage = Properties.Resources.ruler;
            InfoText1 = "Unit of Measure";
            InfoText2 = "This is where you can manage unit.";
            Name = "FrmUnitOfMeasureList";
            Text = "Unit of Measure List";
            Controls.SetChildIndex(pnlBaseBottom, 0);
            Controls.SetChildIndex(pnlInfo, 0);
            Controls.SetChildIndex(pnlBaseToolStrip, 0);
            Controls.SetChildIndex(unitOfMeasureDTODataGridView, 0);
            pnlBaseBottom.ResumeLayout(false);
            pnlBottomButtonHolder.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlInfoText.ResumeLayout(false);
            pnlInfoText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picInfo).EndInit();
            ((System.ComponentModel.ISupportInitialize)unitOfMeasureDTODataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)unitOfMeasureDTOBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView unitOfMeasureDTODataGridView;
        private BindingSource unitOfMeasureDTOBindingSource;
        private DataGridViewTextBoxColumn UnitOfMeasure;
        private DataGridViewTextBoxColumn unitOfMeasureDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn isValidDataGridViewCheckBoxColumn;
    }
}