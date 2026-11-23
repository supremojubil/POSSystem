
using System.Drawing;
using System.Windows.Forms;

namespace POSSystem {
    partial class ucSales {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent() {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblCashier = new Label();
            lblSaleStatus = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            lblSystemName = new Label();
            splitContainer1 = new SplitContainer();
            pnlProductSection = new Panel();
            tlpProductLayout = new TableLayoutPanel();
            pnlProductHeader = new Panel();
            lblProductCount = new Label();
            lblProductsTitle = new Label();
            pnlSearch = new Panel();
            btnClearSearch = new Button();
            txtSearch = new TextBox();
            flpCategories = new FlowLayoutPanel();
            flpProducts = new FlowLayoutPanel();
            pnlCart = new Panel();
            tlpCartLayout = new TableLayoutPanel();
            pnlCartHeader = new Panel();
            lblCartCount = new Label();
            lblCartTitle = new Label();
            pnlCustomer = new Panel();
            btnAddCustomer = new Button();
            cboCustomer = new ComboBox();
            lblCustomer = new Label();
            dgvCart = new DataGridView();
            colCartProductCode = new DataGridViewTextBoxColumn();
            colCartProduct = new DataGridViewTextBoxColumn();
            colCartPrice = new DataGridViewTextBoxColumn();
            colCartQuantity = new DataGridViewTextBoxColumn();
            colCartAmount = new DataGridViewTextBoxColumn();
            colCartRemove = new DataGridViewButtonColumn();
            pnlSummary = new Panel();
            tlpSummary = new TableLayoutPanel();
            lblSubtotal = new Label();
            lblSubtotalValue = new Label();
            lblDiscount = new Label();
            nudDiscount = new NumericUpDown();
            lblTotal = new Label();
            lblTotalValue = new Label();
            pnlPayment = new Panel();
            tlpPayment = new TableLayoutPanel();
            lblPaymentMethod = new Label();
            lblTendered = new Label();
            cboPaymentMethod = new ComboBox();
            nudTendered = new NumericUpDown();
            lblChange = new Label();
            lblChangeValue = new Label();
            pnlActions = new Panel();
            btnProcessPayment = new Button();
            btnClearSale = new Button();
            btnHoldSale = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            pnlProductSection.SuspendLayout();
            tlpProductLayout.SuspendLayout();
            pnlProductHeader.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlCart.SuspendLayout();
            tlpCartLayout.SuspendLayout();
            pnlCartHeader.SuspendLayout();
            pnlCustomer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            pnlSummary.SuspendLayout();
            tlpSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDiscount).BeginInit();
            pnlPayment.SuspendLayout();
            tlpPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTendered).BeginInit();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblCashier);
            pnlHeader.Controls.Add(lblSaleStatus);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSystemName);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 8, 20, 8);
            pnlHeader.Size = new Size(1200, 78);
            pnlHeader.TabIndex = 1;
            // 
            // lblCashier
            // 
            lblCashier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCashier.AutoSize = true;
            lblCashier.Font = new Font("Segoe UI", 9F);
            lblCashier.ForeColor = Color.FromArgb(90, 98, 108);
            lblCashier.Location = new Point(1950, 47);
            lblCashier.Name = "lblCashier";
            lblCashier.Size = new Size(88, 15);
            lblCashier.TabIndex = 0;
            lblCashier.Text = "Cashier: Admin";
            // 
            // lblSaleStatus
            // 
            lblSaleStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSaleStatus.AutoSize = true;
            lblSaleStatus.BackColor = Color.FromArgb(232, 244, 236);
            lblSaleStatus.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSaleStatus.ForeColor = Color.FromArgb(33, 134, 83);
            lblSaleStatus.Location = new Point(1950, 15);
            lblSaleStatus.Name = "lblSaleStatus";
            lblSaleStatus.Padding = new Padding(10, 6, 10, 6);
            lblSaleStatus.Size = new Size(143, 25);
            lblSaleStatus.TabIndex = 1;
            lblSaleStatus.Text = "● NEW TRANSACTION";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblSubtitle.ForeColor = Color.FromArgb(120, 128, 138);
            lblSubtitle.Location = new Point(190, 37);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(104, 15);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Retail point of sale";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(40, 48, 58);
            lblTitle.Location = new Point(20, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(148, 28);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Sales Terminal";
            // 
            // lblSystemName
            // 
            lblSystemName.AutoSize = true;
            lblSystemName.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSystemName.ForeColor = Color.FromArgb(35, 75, 120);
            lblSystemName.Location = new Point(22, 8);
            lblSystemName.Name = "lblSystemName";
            lblSystemName.Size = new Size(73, 13);
            lblSystemName.TabIndex = 4;
            lblSystemName.Text = "POS SYSTEM";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel2;
            splitContainer1.Location = new Point(0, 78);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.FromArgb(245, 247, 250);
            splitContainer1.Panel1.Controls.Add(pnlProductSection);
            splitContainer1.Panel1MinSize = 450;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.White;
            splitContainer1.Panel2.Controls.Add(pnlCart);
            splitContainer1.Panel2MinSize = 350;
            splitContainer1.Size = new Size(1200, 702);
            splitContainer1.SplitterDistance = 450;
            splitContainer1.TabIndex = 0;
            // 
            // pnlProductSection
            // 
            pnlProductSection.BackColor = Color.FromArgb(245, 247, 250);
            pnlProductSection.Controls.Add(tlpProductLayout);
            pnlProductSection.Dock = DockStyle.Fill;
            pnlProductSection.Location = new Point(0, 0);
            pnlProductSection.Name = "pnlProductSection";
            pnlProductSection.Padding = new Padding(18);
            pnlProductSection.Size = new Size(450, 702);
            pnlProductSection.TabIndex = 0;
            // 
            // tlpProductLayout
            // 
            tlpProductLayout.ColumnCount = 1;
            tlpProductLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpProductLayout.Controls.Add(pnlProductHeader, 0, 0);
            tlpProductLayout.Controls.Add(pnlSearch, 0, 1);
            tlpProductLayout.Controls.Add(flpCategories, 0, 2);
            tlpProductLayout.Controls.Add(flpProducts, 0, 3);
            tlpProductLayout.Dock = DockStyle.Fill;
            tlpProductLayout.Location = new Point(18, 18);
            tlpProductLayout.Name = "tlpProductLayout";
            tlpProductLayout.RowCount = 4;
            tlpProductLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpProductLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tlpProductLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpProductLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpProductLayout.Size = new Size(414, 666);
            tlpProductLayout.TabIndex = 0;
            // 
            // pnlProductHeader
            // 
            pnlProductHeader.BackColor = Color.Transparent;
            pnlProductHeader.Controls.Add(lblProductCount);
            pnlProductHeader.Controls.Add(lblProductsTitle);
            pnlProductHeader.Dock = DockStyle.Fill;
            pnlProductHeader.Location = new Point(3, 3);
            pnlProductHeader.Name = "pnlProductHeader";
            pnlProductHeader.Size = new Size(408, 36);
            pnlProductHeader.TabIndex = 0;
            // 
            // lblProductCount
            // 
            lblProductCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblProductCount.AutoSize = true;
            lblProductCount.Font = new Font("Segoe UI", 8.5F);
            lblProductCount.ForeColor = Color.FromArgb(120, 128, 138);
            lblProductCount.Location = new Point(956, 11);
            lblProductCount.Name = "lblProductCount";
            lblProductCount.Size = new Size(63, 15);
            lblProductCount.TabIndex = 0;
            lblProductCount.Text = "0 products";
            // 
            // lblProductsTitle
            // 
            lblProductsTitle.AutoSize = true;
            lblProductsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProductsTitle.ForeColor = Color.FromArgb(45, 52, 60);
            lblProductsTitle.Location = new Point(2, 8);
            lblProductsTitle.Name = "lblProductsTitle";
            lblProductsTitle.Size = new Size(77, 21);
            lblProductsTitle.TabIndex = 1;
            lblProductsTitle.Text = "Products";
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.White;
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(btnClearSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Dock = DockStyle.Fill;
            pnlSearch.Location = new Point(3, 45);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(408, 39);
            pnlSearch.TabIndex = 1;
            // 
            // btnClearSearch
            // 
            btnClearSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearSearch.BackColor = Color.White;
            btnClearSearch.FlatAppearance.BorderSize = 0;
            btnClearSearch.FlatStyle = FlatStyle.Flat;
            btnClearSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearSearch.ForeColor = Color.FromArgb(120, 128, 138);
            btnClearSearch.Location = new Point(969, 3);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(38, 34);
            btnClearSearch.TabIndex = 1;
            btnClearSearch.Text = "✕";
            btnClearSearch.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(12, 11);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Scan barcode or search product name / code...";
            txtSearch.Size = new Size(620, 18);
            txtSearch.TabIndex = 0;
            // 
            // flpCategories
            // 
            flpCategories.AutoScroll = true;
            flpCategories.BackColor = Color.Transparent;
            flpCategories.Dock = DockStyle.Fill;
            flpCategories.Location = new Point(0, 87);
            flpCategories.Margin = new Padding(0);
            flpCategories.Name = "flpCategories";
            flpCategories.Padding = new Padding(0, 7, 0, 0);
            flpCategories.Size = new Size(414, 48);
            flpCategories.TabIndex = 2;
            flpCategories.WrapContents = false;
            // 
            // flpProducts
            // 
            flpProducts.AutoScroll = true;
            flpProducts.BackColor = Color.Transparent;
            flpProducts.Dock = DockStyle.Fill;
            flpProducts.Location = new Point(0, 135);
            flpProducts.Margin = new Padding(0);
            flpProducts.Name = "flpProducts";
            flpProducts.Padding = new Padding(2, 5, 2, 5);
            flpProducts.Size = new Size(414, 531);
            flpProducts.TabIndex = 3;
            // 
            // pnlCart
            // 
            pnlCart.BackColor = Color.White;
            pnlCart.Controls.Add(tlpCartLayout);
            pnlCart.Dock = DockStyle.Fill;
            pnlCart.Location = new Point(0, 0);
            pnlCart.Name = "pnlCart";
            pnlCart.Padding = new Padding(15);
            pnlCart.Size = new Size(746, 702);
            pnlCart.TabIndex = 0;
            // 
            // tlpCartLayout
            // 
            tlpCartLayout.ColumnCount = 1;
            tlpCartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCartLayout.Controls.Add(pnlCartHeader, 0, 0);
            tlpCartLayout.Controls.Add(pnlCustomer, 0, 1);
            tlpCartLayout.Controls.Add(dgvCart, 0, 2);
            tlpCartLayout.Controls.Add(pnlSummary, 0, 3);
            tlpCartLayout.Controls.Add(pnlPayment, 0, 4);
            tlpCartLayout.Controls.Add(pnlActions, 0, 5);
            tlpCartLayout.Dock = DockStyle.Fill;
            tlpCartLayout.Location = new Point(15, 15);
            tlpCartLayout.Name = "tlpCartLayout";
            tlpCartLayout.RowCount = 6;
            tlpCartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpCartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpCartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 122F));
            tlpCartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 125F));
            tlpCartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tlpCartLayout.Size = new Size(716, 672);
            tlpCartLayout.TabIndex = 0;
            // 
            // pnlCartHeader
            // 
            pnlCartHeader.Controls.Add(lblCartCount);
            pnlCartHeader.Controls.Add(lblCartTitle);
            pnlCartHeader.Dock = DockStyle.Fill;
            pnlCartHeader.Location = new Point(3, 3);
            pnlCartHeader.Name = "pnlCartHeader";
            pnlCartHeader.Size = new Size(710, 36);
            pnlCartHeader.TabIndex = 0;
            // 
            // lblCartCount
            // 
            lblCartCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCartCount.AutoSize = true;
            lblCartCount.Font = new Font("Segoe UI", 8.5F);
            lblCartCount.ForeColor = Color.FromArgb(120, 128, 138);
            lblCartCount.Location = new Point(652, 11);
            lblCartCount.Name = "lblCartCount";
            lblCartCount.Size = new Size(45, 15);
            lblCartCount.TabIndex = 0;
            lblCartCount.Text = "0 items";
            // 
            // lblCartTitle
            // 
            lblCartTitle.AutoSize = true;
            lblCartTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCartTitle.ForeColor = Color.FromArgb(45, 52, 60);
            lblCartTitle.Location = new Point(2, 8);
            lblCartTitle.Name = "lblCartTitle";
            lblCartTitle.Size = new Size(114, 21);
            lblCartTitle.TabIndex = 1;
            lblCartTitle.Text = "Current Order";
            // 
            // pnlCustomer
            // 
            pnlCustomer.Controls.Add(btnAddCustomer);
            pnlCustomer.Controls.Add(cboCustomer);
            pnlCustomer.Controls.Add(lblCustomer);
            pnlCustomer.Dock = DockStyle.Fill;
            pnlCustomer.Location = new Point(3, 45);
            pnlCustomer.Name = "pnlCustomer";
            pnlCustomer.Size = new Size(710, 46);
            pnlCustomer.TabIndex = 1;
            // 
            // btnAddCustomer
            // 
            btnAddCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddCustomer.BackColor = Color.FromArgb(232, 241, 250);
            btnAddCustomer.FlatAppearance.BorderSize = 0;
            btnAddCustomer.FlatStyle = FlatStyle.Flat;
            btnAddCustomer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddCustomer.ForeColor = Color.FromArgb(35, 75, 120);
            btnAddCustomer.Location = new Point(662, 23);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(45, 25);
            btnAddCustomer.TabIndex = 1;
            btnAddCustomer.Text = "+";
            btnAddCustomer.UseVisualStyleBackColor = false;
            // 
            // cboCustomer
            // 
            cboCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboCustomer.Font = new Font("Segoe UI", 9F);
            cboCustomer.FormattingEnabled = true;
            cboCustomer.Location = new Point(2, 24);
            cboCustomer.Name = "cboCustomer";
            cboCustomer.Size = new Size(652, 23);
            cboCustomer.TabIndex = 0;
            cboCustomer.Text = "Walk-in Customer";
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCustomer.ForeColor = Color.FromArgb(90, 98, 108);
            lblCustomer.Location = new Point(2, 5);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(71, 15);
            lblCustomer.TabIndex = 2;
            lblCustomer.Text = "CUSTOMER";
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AllowUserToResizeRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCart.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(242, 244, 247);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(75, 83, 93);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCart.ColumnHeadersHeight = 36;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { colCartProductCode, colCartProduct, colCartPrice, colCartQuantity, colCartAmount, colCartRemove });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(45, 52, 60);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(232, 241, 250);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(35, 75, 120);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCart.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.EnableHeadersVisualStyles = false;
            dgvCart.GridColor = Color.FromArgb(235, 238, 242);
            dgvCart.Location = new Point(3, 97);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowTemplate.Height = 42;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(710, 263);
            dgvCart.TabIndex = 2;
            // 
            // colCartProductCode
            // 
            colCartProductCode.HeaderText = "Product Code";
            colCartProductCode.Name = "colCartProductCode";
            colCartProductCode.Visible = false;
            // 
            // colCartProduct
            // 
            colCartProduct.FillWeight = 34F;
            colCartProduct.HeaderText = "PRODUCT";
            colCartProduct.Name = "colCartProduct";
            colCartProduct.ReadOnly = true;
            // 
            // colCartPrice
            // 
            colCartPrice.FillWeight = 18F;
            colCartPrice.HeaderText = "PRICE";
            colCartPrice.Name = "colCartPrice";
            colCartPrice.ReadOnly = true;
            // 
            // colCartQuantity
            // 
            colCartQuantity.FillWeight = 13F;
            colCartQuantity.HeaderText = "QTY";
            colCartQuantity.Name = "colCartQuantity";
            // 
            // colCartAmount
            // 
            colCartAmount.FillWeight = 21F;
            colCartAmount.HeaderText = "AMOUNT";
            colCartAmount.Name = "colCartAmount";
            colCartAmount.ReadOnly = true;
            // 
            // colCartRemove
            // 
            colCartRemove.FillWeight = 14F;
            colCartRemove.HeaderText = "";
            colCartRemove.Name = "colCartRemove";
            colCartRemove.Text = "X";
            colCartRemove.UseColumnTextForButtonValue = true;
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.FromArgb(247, 249, 252);
            pnlSummary.Controls.Add(tlpSummary);
            pnlSummary.Dock = DockStyle.Fill;
            pnlSummary.Location = new Point(3, 366);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Padding = new Padding(10, 6, 10, 6);
            pnlSummary.Size = new Size(710, 116);
            pnlSummary.TabIndex = 3;
            // 
            // tlpSummary
            // 
            tlpSummary.ColumnCount = 2;
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpSummary.Controls.Add(lblSubtotal, 0, 0);
            tlpSummary.Controls.Add(lblSubtotalValue, 1, 0);
            tlpSummary.Controls.Add(lblDiscount, 0, 1);
            tlpSummary.Controls.Add(nudDiscount, 1, 1);
            tlpSummary.Controls.Add(lblTotal, 0, 2);
            tlpSummary.Controls.Add(lblTotalValue, 1, 2);
            tlpSummary.Dock = DockStyle.Fill;
            tlpSummary.Location = new Point(10, 6);
            tlpSummary.Name = "tlpSummary";
            tlpSummary.RowCount = 3;
            tlpSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tlpSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tlpSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tlpSummary.Size = new Size(690, 104);
            tlpSummary.TabIndex = 0;
            // 
            // lblSubtotal
            // 
            lblSubtotal.Dock = DockStyle.Fill;
            lblSubtotal.Font = new Font("Segoe UI", 9F);
            lblSubtotal.ForeColor = Color.FromArgb(90, 98, 108);
            lblSubtotal.Location = new Point(3, 0);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(373, 31);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "Subtotal";
            lblSubtotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubtotalValue
            // 
            lblSubtotalValue.Dock = DockStyle.Fill;
            lblSubtotalValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubtotalValue.ForeColor = Color.FromArgb(45, 52, 60);
            lblSubtotalValue.Location = new Point(382, 0);
            lblSubtotalValue.Name = "lblSubtotalValue";
            lblSubtotalValue.Size = new Size(305, 31);
            lblSubtotalValue.TabIndex = 1;
            lblSubtotalValue.Text = "₱0.00";
            lblSubtotalValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDiscount
            // 
            lblDiscount.Dock = DockStyle.Fill;
            lblDiscount.Font = new Font("Segoe UI", 9F);
            lblDiscount.ForeColor = Color.FromArgb(90, 98, 108);
            lblDiscount.Location = new Point(3, 31);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(373, 31);
            lblDiscount.TabIndex = 2;
            lblDiscount.Text = "Discount Amount";
            lblDiscount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudDiscount
            // 
            nudDiscount.Anchor = AnchorStyles.Right;
            nudDiscount.DecimalPlaces = 2;
            nudDiscount.Font = new Font("Segoe UI", 9F);
            nudDiscount.Location = new Point(547, 35);
            nudDiscount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudDiscount.Name = "nudDiscount";
            nudDiscount.Size = new Size(140, 23);
            nudDiscount.TabIndex = 0;
            nudDiscount.TextAlign = HorizontalAlignment.Right;
            nudDiscount.ThousandsSeparator = true;
            // 
            // lblTotal
            // 
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(45, 52, 60);
            lblTotal.Location = new Point(3, 62);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(373, 42);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "TOTAL AMOUNT";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalValue
            // 
            lblTotalValue.Dock = DockStyle.Fill;
            lblTotalValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotalValue.ForeColor = Color.FromArgb(35, 75, 120);
            lblTotalValue.Location = new Point(382, 62);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(305, 42);
            lblTotalValue.TabIndex = 4;
            lblTotalValue.Text = "₱0.00";
            lblTotalValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlPayment
            // 
            pnlPayment.BackColor = Color.White;
            pnlPayment.Controls.Add(tlpPayment);
            pnlPayment.Dock = DockStyle.Fill;
            pnlPayment.Location = new Point(3, 488);
            pnlPayment.Name = "pnlPayment";
            pnlPayment.Padding = new Padding(2, 5, 2, 5);
            pnlPayment.Size = new Size(710, 119);
            pnlPayment.TabIndex = 4;
            // 
            // tlpPayment
            // 
            tlpPayment.ColumnCount = 2;
            tlpPayment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpPayment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpPayment.Controls.Add(lblPaymentMethod, 0, 0);
            tlpPayment.Controls.Add(lblTendered, 1, 0);
            tlpPayment.Controls.Add(cboPaymentMethod, 0, 1);
            tlpPayment.Controls.Add(nudTendered, 1, 1);
            tlpPayment.Controls.Add(lblChange, 0, 2);
            tlpPayment.Controls.Add(lblChangeValue, 1, 2);
            tlpPayment.Dock = DockStyle.Fill;
            tlpPayment.Location = new Point(2, 5);
            tlpPayment.Name = "tlpPayment";
            tlpPayment.RowCount = 3;
            tlpPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpPayment.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpPayment.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPayment.Size = new Size(706, 109);
            tlpPayment.TabIndex = 0;
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.Dock = DockStyle.Fill;
            lblPaymentMethod.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPaymentMethod.ForeColor = Color.FromArgb(75, 83, 93);
            lblPaymentMethod.Location = new Point(3, 0);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(347, 22);
            lblPaymentMethod.TabIndex = 0;
            lblPaymentMethod.Text = "PAYMENT METHOD";
            lblPaymentMethod.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTendered
            // 
            lblTendered.Dock = DockStyle.Fill;
            lblTendered.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblTendered.ForeColor = Color.FromArgb(75, 83, 93);
            lblTendered.Location = new Point(356, 0);
            lblTendered.Name = "lblTendered";
            lblTendered.Size = new Size(347, 22);
            lblTendered.TabIndex = 1;
            lblTendered.Text = "AMOUNT TENDERED";
            lblTendered.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboPaymentMethod
            // 
            cboPaymentMethod.Dock = DockStyle.Fill;
            cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaymentMethod.Font = new Font("Segoe UI", 9F);
            cboPaymentMethod.FormattingEnabled = true;
            cboPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Maya", "Bank Transfer", "Card" });
            cboPaymentMethod.Location = new Point(3, 25);
            cboPaymentMethod.Name = "cboPaymentMethod";
            cboPaymentMethod.Size = new Size(347, 23);
            cboPaymentMethod.TabIndex = 0;
            // 
            // nudTendered
            // 
            nudTendered.DecimalPlaces = 2;
            nudTendered.Dock = DockStyle.Fill;
            nudTendered.Font = new Font("Segoe UI", 9F);
            nudTendered.Location = new Point(356, 25);
            nudTendered.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudTendered.Name = "nudTendered";
            nudTendered.Size = new Size(347, 23);
            nudTendered.TabIndex = 1;
            nudTendered.TextAlign = HorizontalAlignment.Right;
            nudTendered.ThousandsSeparator = true;
            // 
            // lblChange
            // 
            lblChange.Dock = DockStyle.Fill;
            lblChange.Font = new Font("Segoe UI", 9F);
            lblChange.ForeColor = Color.FromArgb(90, 98, 108);
            lblChange.Location = new Point(3, 56);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(347, 53);
            lblChange.TabIndex = 2;
            lblChange.Text = "CHANGE";
            lblChange.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblChangeValue
            // 
            lblChangeValue.Dock = DockStyle.Fill;
            lblChangeValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblChangeValue.ForeColor = Color.FromArgb(33, 134, 83);
            lblChangeValue.Location = new Point(356, 56);
            lblChangeValue.Name = "lblChangeValue";
            lblChangeValue.Size = new Size(347, 53);
            lblChangeValue.TabIndex = 3;
            lblChangeValue.Text = "₱0.00";
            lblChangeValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(btnProcessPayment);
            pnlActions.Controls.Add(btnClearSale);
            pnlActions.Controls.Add(btnHoldSale);
            pnlActions.Dock = DockStyle.Fill;
            pnlActions.Location = new Point(3, 613);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(0, 7, 0, 0);
            pnlActions.Size = new Size(710, 56);
            pnlActions.TabIndex = 5;
            // 
            // btnProcessPayment
            // 
            btnProcessPayment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnProcessPayment.BackColor = Color.FromArgb(33, 134, 83);
            btnProcessPayment.FlatAppearance.BorderSize = 0;
            btnProcessPayment.FlatStyle = FlatStyle.Flat;
            btnProcessPayment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnProcessPayment.ForeColor = Color.White;
            btnProcessPayment.Location = new Point(172, 8);
            btnProcessPayment.Name = "btnProcessPayment";
            btnProcessPayment.Size = new Size(528, 42);
            btnProcessPayment.TabIndex = 2;
            btnProcessPayment.Text = "CHARGE";
            btnProcessPayment.UseVisualStyleBackColor = false;
            // 
            // btnClearSale
            // 
            btnClearSale.BackColor = Color.White;
            btnClearSale.FlatAppearance.BorderColor = Color.FromArgb(217, 83, 79);
            btnClearSale.FlatStyle = FlatStyle.Flat;
            btnClearSale.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnClearSale.ForeColor = Color.FromArgb(217, 83, 79);
            btnClearSale.Location = new Point(88, 8);
            btnClearSale.Name = "btnClearSale";
            btnClearSale.Size = new Size(78, 42);
            btnClearSale.TabIndex = 1;
            btnClearSale.Text = "CLEAR";
            btnClearSale.UseVisualStyleBackColor = false;
            // 
            // btnHoldSale
            // 
            btnHoldSale.BackColor = Color.White;
            btnHoldSale.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 222);
            btnHoldSale.FlatStyle = FlatStyle.Flat;
            btnHoldSale.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnHoldSale.ForeColor = Color.FromArgb(75, 83, 93);
            btnHoldSale.Location = new Point(2, 8);
            btnHoldSale.Name = "btnHoldSale";
            btnHoldSale.Size = new Size(82, 42);
            btnHoldSale.TabIndex = 0;
            btnHoldSale.Text = "HOLD";
            btnHoldSale.UseVisualStyleBackColor = false;
            // 
            // ucSales
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(splitContainer1);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(900, 600);
            Name = "ucSales";
            Size = new Size(1200, 780);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            pnlProductSection.ResumeLayout(false);
            tlpProductLayout.ResumeLayout(false);
            pnlProductHeader.ResumeLayout(false);
            pnlProductHeader.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlCart.ResumeLayout(false);
            tlpCartLayout.ResumeLayout(false);
            pnlCartHeader.ResumeLayout(false);
            pnlCartHeader.PerformLayout();
            pnlCustomer.ResumeLayout(false);
            pnlCustomer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            pnlSummary.ResumeLayout(false);
            tlpSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudDiscount).EndInit();
            pnlPayment.ResumeLayout(false);
            tlpPayment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudTendered).EndInit();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblSystemName;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblCashier;
        private Label lblSaleStatus;

        private SplitContainer splitContainer1;

        private Panel pnlProductSection;
        private TableLayoutPanel tlpProductLayout;
        private Panel pnlProductHeader;
        private Label lblProductsTitle;
        private Label lblProductCount;
        private Panel pnlSearch;
        private TextBox txtSearch;
        private Button btnClearSearch;
        private FlowLayoutPanel flpCategories;
        private FlowLayoutPanel flpProducts;

        private Panel pnlCart;
        private TableLayoutPanel tlpCartLayout;
        private Panel pnlCartHeader;
        private Label lblCartTitle;
        private Label lblCartCount;

        private Panel pnlCustomer;
        private Label lblCustomer;
        private ComboBox cboCustomer;
        private Button btnAddCustomer;

        private DataGridView dgvCart;
        private DataGridViewTextBoxColumn colCartProductCode;
        private DataGridViewTextBoxColumn colCartProduct;
        private DataGridViewTextBoxColumn colCartPrice;
        private DataGridViewTextBoxColumn colCartQuantity;
        private DataGridViewTextBoxColumn colCartAmount;
        private DataGridViewButtonColumn colCartRemove;

        private Panel pnlSummary;
        private TableLayoutPanel tlpSummary;
        private Label lblSubtotal;
        private Label lblSubtotalValue;
        private Label lblDiscount;
        private NumericUpDown nudDiscount;
        private Label lblTotal;
        private Label lblTotalValue;

        private Panel pnlPayment;
        private TableLayoutPanel tlpPayment;
        private Label lblPaymentMethod;
        private ComboBox cboPaymentMethod;
        private Label lblTendered;
        private NumericUpDown nudTendered;
        private Label lblChange;
        private Label lblChangeValue;

        private Panel pnlActions;
        private Button btnHoldSale;
        private Button btnClearSale;
        private Button btnProcessPayment;
    }
}
