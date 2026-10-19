namespace POSSystem {
    partial class FrmMainNew {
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            btnUserList = new Button();
            btnProductCategory = new Button();
            btnUnitOfMeasure = new Button();
            lblInventoryManagement = new Label();
            btnLogout = new Button();
            btnSettings = new Button();
            btnReports = new Button();
            btnSupplierPayment = new Button();
            btnCustomerPayment = new Button();
            lblPaymentMenu = new Label();
            btnReceive = new Button();
            btnWarehouse = new Button();
            lblInventoryMenu = new Label();
            btnSuppliers = new Button();
            btnCustomers = new Button();
            btnProducts = new Button();
            lblSalesMenu = new Label();
            btnSales = new Button();
            btnDashboard = new Button();
            pnlLogo = new Panel();
            lblLogoSub = new Label();
            lblLogo = new Label();
            pnlMain = new Panel();
            pnlContent = new Panel();
            lblWelcomeSub = new Label();
            lblWelcome = new Label();
            pnlRecentTransactions = new Panel();
            dgvRecentTransactions = new DataGridView();
            lblRecentTransactionsTitle = new Label();
            pnlQuickActions = new Panel();
            btnNewProduct = new Button();
            btnNewCustomer = new Button();
            btnReceiveStock = new Button();
            btnNewSale = new Button();
            lblQuickActionsTitle = new Label();
            pnlSalesOverview = new Panel();
            lblSalesOverviewSub = new Label();
            lblSalesOverviewTitle = new Label();
            pnlCardLowStock = new Panel();
            lblLowStockIcon = new Label();
            lblLowStockValue = new Label();
            lblLowStockTitle = new Label();
            pnlCardProducts = new Panel();
            lblProductsIcon = new Label();
            lblProductsValue = new Label();
            lblProductsTitle = new Label();
            pnlCardOrders = new Panel();
            lblOrdersIcon = new Label();
            lblOrdersValue = new Label();
            lblOrdersTitle = new Label();
            pnlCardSales = new Panel();
            lblSalesIcon = new Label();
            lblSalesValue = new Label();
            lblSalesTitle = new Label();
            pnlHeader = new Panel();
            lblUserIcon = new Label();
            lblUser = new Label();
            lblDate = new Label();
            lblPageTitle = new Label();
            pnlSidebar.SuspendLayout();
            pnlLogo.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlRecentTransactions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentTransactions).BeginInit();
            pnlQuickActions.SuspendLayout();
            pnlSalesOverview.SuspendLayout();
            pnlCardLowStock.SuspendLayout();
            pnlCardProducts.SuspendLayout();
            pnlCardOrders.SuspendLayout();
            pnlCardSales.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(31, 41, 55);
            pnlSidebar.Controls.Add(btnUserList);
            pnlSidebar.Controls.Add(btnProductCategory);
            pnlSidebar.Controls.Add(btnUnitOfMeasure);
            pnlSidebar.Controls.Add(lblInventoryManagement);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnSettings);
            pnlSidebar.Controls.Add(btnReports);
            pnlSidebar.Controls.Add(btnSupplierPayment);
            pnlSidebar.Controls.Add(btnCustomerPayment);
            pnlSidebar.Controls.Add(lblPaymentMenu);
            pnlSidebar.Controls.Add(btnReceive);
            pnlSidebar.Controls.Add(btnWarehouse);
            pnlSidebar.Controls.Add(lblInventoryMenu);
            pnlSidebar.Controls.Add(btnSuppliers);
            pnlSidebar.Controls.Add(btnCustomers);
            pnlSidebar.Controls.Add(btnProducts);
            pnlSidebar.Controls.Add(lblSalesMenu);
            pnlSidebar.Controls.Add(btnSales);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(230, 823);
            pnlSidebar.TabIndex = 1;
            // 
            // btnUserList
            // 
            btnUserList.BackColor = Color.FromArgb(31, 41, 55);
            btnUserList.FlatAppearance.BorderSize = 0;
            btnUserList.FlatStyle = FlatStyle.Flat;
            btnUserList.Font = new Font("Segoe UI", 9.5F);
            btnUserList.ForeColor = Color.FromArgb(209, 213, 219);
            btnUserList.Location = new Point(11, 610);
            btnUserList.Name = "btnUserList";
            btnUserList.Padding = new Padding(12, 0, 0, 0);
            btnUserList.Size = new Size(206, 34);
            btnUserList.TabIndex = 19;
            btnUserList.Text = "👤   User List ";
            btnUserList.TextAlign = ContentAlignment.MiddleLeft;
            btnUserList.UseVisualStyleBackColor = false;
            btnUserList.Click += btnUserList_Click;
            // 
            // btnProductCategory
            // 
            btnProductCategory.BackColor = Color.FromArgb(31, 41, 55);
            btnProductCategory.FlatAppearance.BorderSize = 0;
            btnProductCategory.FlatStyle = FlatStyle.Flat;
            btnProductCategory.Font = new Font("Segoe UI", 9.5F);
            btnProductCategory.ForeColor = Color.FromArgb(209, 213, 219);
            btnProductCategory.Location = new Point(11, 469);
            btnProductCategory.Name = "btnProductCategory";
            btnProductCategory.Padding = new Padding(12, 0, 0, 0);
            btnProductCategory.Size = new Size(206, 34);
            btnProductCategory.TabIndex = 18;
            btnProductCategory.Text = "📦   Product Category";
            btnProductCategory.TextAlign = ContentAlignment.MiddleLeft;
            btnProductCategory.UseVisualStyleBackColor = false;
            btnProductCategory.Click += btnProductCategory_Click;
            // 
            // btnUnitOfMeasure
            // 
            btnUnitOfMeasure.BackColor = Color.FromArgb(31, 41, 55);
            btnUnitOfMeasure.FlatAppearance.BorderSize = 0;
            btnUnitOfMeasure.FlatStyle = FlatStyle.Flat;
            btnUnitOfMeasure.Font = new Font("Segoe UI", 9.5F);
            btnUnitOfMeasure.ForeColor = Color.FromArgb(209, 213, 219);
            btnUnitOfMeasure.Location = new Point(11, 435);
            btnUnitOfMeasure.Name = "btnUnitOfMeasure";
            btnUnitOfMeasure.Padding = new Padding(12, 0, 0, 0);
            btnUnitOfMeasure.Size = new Size(206, 34);
            btnUnitOfMeasure.TabIndex = 17;
            btnUnitOfMeasure.Text = "📏   Unit of Measure";
            btnUnitOfMeasure.TextAlign = ContentAlignment.MiddleLeft;
            btnUnitOfMeasure.UseVisualStyleBackColor = false;
            btnUnitOfMeasure.Click += btnUnitOfMeasure_Click;
            // 
            // lblInventoryManagement
            // 
            lblInventoryManagement.AutoSize = true;
            lblInventoryManagement.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblInventoryManagement.ForeColor = Color.FromArgb(107, 114, 128);
            lblInventoryManagement.Location = new Point(20, 416);
            lblInventoryManagement.Name = "lblInventoryManagement";
            lblInventoryManagement.Size = new Size(154, 13);
            lblInventoryManagement.TabIndex = 16;
            lblInventoryManagement.Text = "INVENTORY MANAGEMENT";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(31, 41, 55);
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F);
            btnLogout.ForeColor = Color.FromArgb(248, 113, 113);
            btnLogout.Location = new Point(0, 783);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(25, 0, 0, 0);
            btnLogout.Size = new Size(230, 40);
            btnLogout.TabIndex = 15;
            btnLogout.Text = "⇥   Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnSettings
            // 
            btnSettings.BackColor = Color.FromArgb(31, 41, 55);
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Segoe UI", 9.5F);
            btnSettings.ForeColor = Color.FromArgb(209, 213, 219);
            btnSettings.Location = new Point(12, 692);
            btnSettings.Name = "btnSettings";
            btnSettings.Padding = new Padding(12, 0, 0, 0);
            btnSettings.Size = new Size(206, 34);
            btnSettings.TabIndex = 14;
            btnSettings.Text = "⚙   Settings";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.UseVisualStyleBackColor = false;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(31, 41, 55);
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 9.5F);
            btnReports.ForeColor = Color.FromArgb(209, 213, 219);
            btnReports.Location = new Point(12, 658);
            btnReports.Name = "btnReports";
            btnReports.Padding = new Padding(12, 0, 0, 0);
            btnReports.Size = new Size(206, 34);
            btnReports.TabIndex = 13;
            btnReports.Text = "▤   Reports";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.UseVisualStyleBackColor = false;
            // 
            // btnSupplierPayment
            // 
            btnSupplierPayment.BackColor = Color.FromArgb(31, 41, 55);
            btnSupplierPayment.FlatAppearance.BorderSize = 0;
            btnSupplierPayment.FlatStyle = FlatStyle.Flat;
            btnSupplierPayment.Font = new Font("Segoe UI", 9.5F);
            btnSupplierPayment.ForeColor = Color.FromArgb(209, 213, 219);
            btnSupplierPayment.Location = new Point(12, 570);
            btnSupplierPayment.Name = "btnSupplierPayment";
            btnSupplierPayment.Padding = new Padding(12, 0, 0, 0);
            btnSupplierPayment.Size = new Size(206, 34);
            btnSupplierPayment.TabIndex = 12;
            btnSupplierPayment.Text = "₱   Supplier Payment";
            btnSupplierPayment.TextAlign = ContentAlignment.MiddleLeft;
            btnSupplierPayment.UseVisualStyleBackColor = false;
            // 
            // btnCustomerPayment
            // 
            btnCustomerPayment.BackColor = Color.FromArgb(31, 41, 55);
            btnCustomerPayment.FlatAppearance.BorderSize = 0;
            btnCustomerPayment.FlatStyle = FlatStyle.Flat;
            btnCustomerPayment.Font = new Font("Segoe UI", 9.5F);
            btnCustomerPayment.ForeColor = Color.FromArgb(209, 213, 219);
            btnCustomerPayment.Location = new Point(12, 536);
            btnCustomerPayment.Name = "btnCustomerPayment";
            btnCustomerPayment.Padding = new Padding(12, 0, 0, 0);
            btnCustomerPayment.Size = new Size(206, 34);
            btnCustomerPayment.TabIndex = 11;
            btnCustomerPayment.Text = "₱   Customer Payment";
            btnCustomerPayment.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomerPayment.UseVisualStyleBackColor = false;
            // 
            // lblPaymentMenu
            // 
            lblPaymentMenu.AutoSize = true;
            lblPaymentMenu.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPaymentMenu.ForeColor = Color.FromArgb(107, 114, 128);
            lblPaymentMenu.Location = new Point(18, 516);
            lblPaymentMenu.Name = "lblPaymentMenu";
            lblPaymentMenu.Size = new Size(65, 13);
            lblPaymentMenu.TabIndex = 10;
            lblPaymentMenu.Text = "PAYMENTS";
            // 
            // btnReceive
            // 
            btnReceive.BackColor = Color.FromArgb(31, 41, 55);
            btnReceive.FlatAppearance.BorderSize = 0;
            btnReceive.FlatStyle = FlatStyle.Flat;
            btnReceive.Font = new Font("Segoe UI", 9.5F);
            btnReceive.ForeColor = Color.FromArgb(209, 213, 219);
            btnReceive.Location = new Point(12, 375);
            btnReceive.Name = "btnReceive";
            btnReceive.Padding = new Padding(12, 0, 0, 0);
            btnReceive.Size = new Size(206, 34);
            btnReceive.TabIndex = 9;
            btnReceive.Text = "↓   Receive Stock";
            btnReceive.TextAlign = ContentAlignment.MiddleLeft;
            btnReceive.UseVisualStyleBackColor = false;
            // 
            // btnWarehouse
            // 
            btnWarehouse.BackColor = Color.FromArgb(31, 41, 55);
            btnWarehouse.FlatAppearance.BorderSize = 0;
            btnWarehouse.FlatStyle = FlatStyle.Flat;
            btnWarehouse.Font = new Font("Segoe UI", 9.5F);
            btnWarehouse.ForeColor = Color.FromArgb(209, 213, 219);
            btnWarehouse.Location = new Point(12, 341);
            btnWarehouse.Name = "btnWarehouse";
            btnWarehouse.Padding = new Padding(12, 0, 0, 0);
            btnWarehouse.Size = new Size(206, 34);
            btnWarehouse.TabIndex = 8;
            btnWarehouse.Text = "▥   Warehouse";
            btnWarehouse.TextAlign = ContentAlignment.MiddleLeft;
            btnWarehouse.UseVisualStyleBackColor = false;
            btnWarehouse.Click += btnWarehouse_Click;
            // 
            // lblInventoryMenu
            // 
            lblInventoryMenu.AutoSize = true;
            lblInventoryMenu.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblInventoryMenu.ForeColor = Color.FromArgb(107, 114, 128);
            lblInventoryMenu.Location = new Point(18, 321);
            lblInventoryMenu.Name = "lblInventoryMenu";
            lblInventoryMenu.Size = new Size(69, 13);
            lblInventoryMenu.TabIndex = 7;
            lblInventoryMenu.Text = "INVENTORY";
            // 
            // btnSuppliers
            // 
            btnSuppliers.BackColor = Color.FromArgb(31, 41, 55);
            btnSuppliers.FlatAppearance.BorderSize = 0;
            btnSuppliers.FlatStyle = FlatStyle.Flat;
            btnSuppliers.Font = new Font("Segoe UI", 9.5F);
            btnSuppliers.ForeColor = Color.FromArgb(209, 213, 219);
            btnSuppliers.Location = new Point(12, 275);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Padding = new Padding(12, 0, 0, 0);
            btnSuppliers.Size = new Size(206, 34);
            btnSuppliers.TabIndex = 6;
            btnSuppliers.Text = "♙   Suppliers";
            btnSuppliers.TextAlign = ContentAlignment.MiddleLeft;
            btnSuppliers.UseVisualStyleBackColor = false;
            // 
            // btnCustomers
            // 
            btnCustomers.BackColor = Color.FromArgb(31, 41, 55);
            btnCustomers.FlatAppearance.BorderSize = 0;
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.Font = new Font("Segoe UI", 9.5F);
            btnCustomers.ForeColor = Color.FromArgb(209, 213, 219);
            btnCustomers.Location = new Point(12, 241);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Padding = new Padding(12, 0, 0, 0);
            btnCustomers.Size = new Size(206, 34);
            btnCustomers.TabIndex = 5;
            btnCustomers.Text = "♙   Customers";
            btnCustomers.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomers.UseVisualStyleBackColor = false;
            // 
            // btnProducts
            // 
            btnProducts.BackColor = Color.FromArgb(31, 41, 55);
            btnProducts.FlatAppearance.BorderSize = 0;
            btnProducts.FlatStyle = FlatStyle.Flat;
            btnProducts.Font = new Font("Segoe UI", 9.5F);
            btnProducts.ForeColor = Color.FromArgb(209, 213, 219);
            btnProducts.Location = new Point(12, 207);
            btnProducts.Name = "btnProducts";
            btnProducts.Padding = new Padding(12, 0, 0, 0);
            btnProducts.Size = new Size(206, 34);
            btnProducts.TabIndex = 4;
            btnProducts.Text = "▦   Products";
            btnProducts.TextAlign = ContentAlignment.MiddleLeft;
            btnProducts.UseVisualStyleBackColor = false;
            btnProducts.Click += btnProducts_Click;
            // 
            // lblSalesMenu
            // 
            lblSalesMenu.AutoSize = true;
            lblSalesMenu.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSalesMenu.ForeColor = Color.FromArgb(107, 114, 128);
            lblSalesMenu.Location = new Point(18, 153);
            lblSalesMenu.Name = "lblSalesMenu";
            lblSalesMenu.Size = new Size(39, 13);
            lblSalesMenu.TabIndex = 2;
            lblSalesMenu.Text = "SALES";
            // 
            // btnSales
            // 
            btnSales.BackColor = Color.FromArgb(31, 41, 55);
            btnSales.FlatAppearance.BorderSize = 0;
            btnSales.FlatStyle = FlatStyle.Flat;
            btnSales.Font = new Font("Segoe UI", 9.5F);
            btnSales.ForeColor = Color.FromArgb(209, 213, 219);
            btnSales.Location = new Point(12, 173);
            btnSales.Name = "btnSales";
            btnSales.Padding = new Padding(12, 0, 0, 0);
            btnSales.Size = new Size(206, 34);
            btnSales.TabIndex = 3;
            btnSales.Text = "▤   Sales";
            btnSales.TextAlign = ContentAlignment.MiddleLeft;
            btnSales.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(37, 99, 235);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9.5F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(12, 110);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(12, 0, 0, 0);
            btnDashboard.Size = new Size(206, 36);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "▣   Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pnlLogo
            // 
            pnlLogo.BackColor = Color.FromArgb(17, 24, 39);
            pnlLogo.Controls.Add(lblLogoSub);
            pnlLogo.Controls.Add(lblLogo);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(230, 95);
            pnlLogo.TabIndex = 0;
            // 
            // lblLogoSub
            // 
            lblLogoSub.AutoSize = true;
            lblLogoSub.Font = new Font("Segoe UI", 8.5F);
            lblLogoSub.ForeColor = Color.FromArgb(156, 163, 175);
            lblLogoSub.Location = new Point(27, 55);
            lblLogoSub.Name = "lblLogoSub";
            lblLogoSub.Size = new Size(114, 15);
            lblLogoSub.TabIndex = 1;
            lblLogoSub.Text = "Point of Sale System";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(24, 19);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(151, 31);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "POS SYSTEM";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(243, 244, 246);
            pnlMain.Controls.Add(pnlContent);
            pnlMain.Controls.Add(pnlHeader);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(230, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1150, 823);
            pnlMain.TabIndex = 2;
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.BackColor = Color.FromArgb(243, 244, 246);
            pnlContent.Controls.Add(lblWelcomeSub);
            pnlContent.Controls.Add(lblWelcome);
            pnlContent.Controls.Add(pnlRecentTransactions);
            pnlContent.Controls.Add(pnlQuickActions);
            pnlContent.Controls.Add(pnlSalesOverview);
            pnlContent.Controls.Add(pnlCardLowStock);
            pnlContent.Controls.Add(pnlCardProducts);
            pnlContent.Controls.Add(pnlCardOrders);
            pnlContent.Controls.Add(pnlCardSales);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 70);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(30);
            pnlContent.Size = new Size(1150, 753);
            pnlContent.TabIndex = 1;
            // 
            // lblWelcomeSub
            // 
            lblWelcomeSub.AutoSize = true;
            lblWelcomeSub.Font = new Font("Segoe UI", 9.5F);
            lblWelcomeSub.ForeColor = Color.FromArgb(107, 114, 128);
            lblWelcomeSub.Location = new Point(35, 67);
            lblWelcomeSub.Name = "lblWelcomeSub";
            lblWelcomeSub.Size = new Size(306, 17);
            lblWelcomeSub.TabIndex = 10;
            lblWelcomeSub.Text = "Here is what's happening with your business today.";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(17, 24, 39);
            lblWelcome.Location = new Point(33, 28);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(303, 37);
            lblWelcome.TabIndex = 9;
            lblWelcome.Text = "Welcome back, Admin";
            // 
            // pnlRecentTransactions
            // 
            pnlRecentTransactions.BackColor = Color.White;
            pnlRecentTransactions.Controls.Add(dgvRecentTransactions);
            pnlRecentTransactions.Controls.Add(lblRecentTransactionsTitle);
            pnlRecentTransactions.Location = new Point(30, 505);
            pnlRecentTransactions.Name = "pnlRecentTransactions";
            pnlRecentTransactions.Size = new Size(1045, 250);
            pnlRecentTransactions.TabIndex = 8;
            // 
            // dgvRecentTransactions
            // 
            dgvRecentTransactions.AllowUserToAddRows = false;
            dgvRecentTransactions.AllowUserToDeleteRows = false;
            dgvRecentTransactions.AllowUserToResizeRows = false;
            dgvRecentTransactions.BackgroundColor = Color.White;
            dgvRecentTransactions.BorderStyle = BorderStyle.None;
            dgvRecentTransactions.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentTransactions.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(75, 85, 99);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRecentTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecentTransactions.ColumnHeadersHeight = 35;
            dgvRecentTransactions.EnableHeadersVisualStyles = false;
            dgvRecentTransactions.Location = new Point(20, 55);
            dgvRecentTransactions.MultiSelect = false;
            dgvRecentTransactions.Name = "dgvRecentTransactions";
            dgvRecentTransactions.ReadOnly = true;
            dgvRecentTransactions.RowHeadersVisible = false;
            dgvRecentTransactions.RowTemplate.Height = 32;
            dgvRecentTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentTransactions.Size = new Size(1005, 175);
            dgvRecentTransactions.TabIndex = 1;
            // 
            // lblRecentTransactionsTitle
            // 
            lblRecentTransactionsTitle.AutoSize = true;
            lblRecentTransactionsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecentTransactionsTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblRecentTransactionsTitle.Location = new Point(20, 18);
            lblRecentTransactionsTitle.Name = "lblRecentTransactionsTitle";
            lblRecentTransactionsTitle.Size = new Size(149, 20);
            lblRecentTransactionsTitle.TabIndex = 2;
            lblRecentTransactionsTitle.Text = "Recent Transactions";
            // 
            // pnlQuickActions
            // 
            pnlQuickActions.BackColor = Color.White;
            pnlQuickActions.Controls.Add(btnNewProduct);
            pnlQuickActions.Controls.Add(btnNewCustomer);
            pnlQuickActions.Controls.Add(btnReceiveStock);
            pnlQuickActions.Controls.Add(btnNewSale);
            pnlQuickActions.Controls.Add(lblQuickActionsTitle);
            pnlQuickActions.Location = new Point(750, 235);
            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Size = new Size(325, 250);
            pnlQuickActions.TabIndex = 7;
            // 
            // btnNewProduct
            // 
            btnNewProduct.BackColor = Color.FromArgb(249, 250, 251);
            btnNewProduct.FlatAppearance.BorderColor = Color.FromArgb(229, 231, 235);
            btnNewProduct.FlatStyle = FlatStyle.Flat;
            btnNewProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNewProduct.ForeColor = Color.FromArgb(55, 65, 81);
            btnNewProduct.Location = new Point(20, 190);
            btnNewProduct.Name = "btnNewProduct";
            btnNewProduct.Padding = new Padding(12, 0, 0, 0);
            btnNewProduct.Size = new Size(285, 35);
            btnNewProduct.TabIndex = 4;
            btnNewProduct.Text = "＋  New Product";
            btnNewProduct.TextAlign = ContentAlignment.MiddleLeft;
            btnNewProduct.UseVisualStyleBackColor = false;
            // 
            // btnNewCustomer
            // 
            btnNewCustomer.BackColor = Color.FromArgb(249, 250, 251);
            btnNewCustomer.FlatAppearance.BorderColor = Color.FromArgb(229, 231, 235);
            btnNewCustomer.FlatStyle = FlatStyle.Flat;
            btnNewCustomer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNewCustomer.ForeColor = Color.FromArgb(55, 65, 81);
            btnNewCustomer.Location = new Point(20, 145);
            btnNewCustomer.Name = "btnNewCustomer";
            btnNewCustomer.Padding = new Padding(12, 0, 0, 0);
            btnNewCustomer.Size = new Size(285, 35);
            btnNewCustomer.TabIndex = 3;
            btnNewCustomer.Text = "＋  New Customer";
            btnNewCustomer.TextAlign = ContentAlignment.MiddleLeft;
            btnNewCustomer.UseVisualStyleBackColor = false;
            // 
            // btnReceiveStock
            // 
            btnReceiveStock.BackColor = Color.FromArgb(249, 250, 251);
            btnReceiveStock.FlatAppearance.BorderColor = Color.FromArgb(229, 231, 235);
            btnReceiveStock.FlatStyle = FlatStyle.Flat;
            btnReceiveStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReceiveStock.ForeColor = Color.FromArgb(55, 65, 81);
            btnReceiveStock.Location = new Point(20, 100);
            btnReceiveStock.Name = "btnReceiveStock";
            btnReceiveStock.Padding = new Padding(12, 0, 0, 0);
            btnReceiveStock.Size = new Size(285, 35);
            btnReceiveStock.TabIndex = 2;
            btnReceiveStock.Text = "↓  Receive Stock";
            btnReceiveStock.TextAlign = ContentAlignment.MiddleLeft;
            btnReceiveStock.UseVisualStyleBackColor = false;
            // 
            // btnNewSale
            // 
            btnNewSale.BackColor = Color.FromArgb(249, 250, 251);
            btnNewSale.FlatAppearance.BorderColor = Color.FromArgb(229, 231, 235);
            btnNewSale.FlatStyle = FlatStyle.Flat;
            btnNewSale.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNewSale.ForeColor = Color.FromArgb(55, 65, 81);
            btnNewSale.Location = new Point(20, 55);
            btnNewSale.Name = "btnNewSale";
            btnNewSale.Padding = new Padding(12, 0, 0, 0);
            btnNewSale.Size = new Size(285, 35);
            btnNewSale.TabIndex = 1;
            btnNewSale.Text = "＋  New Sale";
            btnNewSale.TextAlign = ContentAlignment.MiddleLeft;
            btnNewSale.UseVisualStyleBackColor = false;
            // 
            // lblQuickActionsTitle
            // 
            lblQuickActionsTitle.AutoSize = true;
            lblQuickActionsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblQuickActionsTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblQuickActionsTitle.Location = new Point(20, 18);
            lblQuickActionsTitle.Name = "lblQuickActionsTitle";
            lblQuickActionsTitle.Size = new Size(105, 20);
            lblQuickActionsTitle.TabIndex = 5;
            lblQuickActionsTitle.Text = "Quick Actions";
            // 
            // pnlSalesOverview
            // 
            pnlSalesOverview.BackColor = Color.White;
            pnlSalesOverview.Controls.Add(lblSalesOverviewSub);
            pnlSalesOverview.Controls.Add(lblSalesOverviewTitle);
            pnlSalesOverview.Location = new Point(30, 235);
            pnlSalesOverview.Name = "pnlSalesOverview";
            pnlSalesOverview.Size = new Size(700, 250);
            pnlSalesOverview.TabIndex = 6;
            // 
            // lblSalesOverviewSub
            // 
            lblSalesOverviewSub.AutoSize = true;
            lblSalesOverviewSub.Font = new Font("Segoe UI", 8.5F);
            lblSalesOverviewSub.ForeColor = Color.FromArgb(107, 114, 128);
            lblSalesOverviewSub.Location = new Point(20, 43);
            lblSalesOverviewSub.Name = "lblSalesOverviewSub";
            lblSalesOverviewSub.Size = new Size(220, 15);
            lblSalesOverviewSub.TabIndex = 0;
            lblSalesOverviewSub.Text = "Sales performance for the current period";
            // 
            // lblSalesOverviewTitle
            // 
            lblSalesOverviewTitle.AutoSize = true;
            lblSalesOverviewTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSalesOverviewTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblSalesOverviewTitle.Location = new Point(20, 18);
            lblSalesOverviewTitle.Name = "lblSalesOverviewTitle";
            lblSalesOverviewTitle.Size = new Size(114, 20);
            lblSalesOverviewTitle.TabIndex = 1;
            lblSalesOverviewTitle.Text = "Sales Overview";
            // 
            // pnlCardLowStock
            // 
            pnlCardLowStock.BackColor = Color.White;
            pnlCardLowStock.Controls.Add(lblLowStockIcon);
            pnlCardLowStock.Controls.Add(lblLowStockValue);
            pnlCardLowStock.Controls.Add(lblLowStockTitle);
            pnlCardLowStock.Location = new Point(825, 95);
            pnlCardLowStock.Name = "pnlCardLowStock";
            pnlCardLowStock.Size = new Size(250, 120);
            pnlCardLowStock.TabIndex = 5;
            // 
            // lblLowStockIcon
            // 
            lblLowStockIcon.BackColor = Color.FromArgb(254, 242, 242);
            lblLowStockIcon.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLowStockIcon.ForeColor = Color.FromArgb(220, 38, 38);
            lblLowStockIcon.Location = new Point(190, 15);
            lblLowStockIcon.Name = "lblLowStockIcon";
            lblLowStockIcon.Size = new Size(40, 40);
            lblLowStockIcon.TabIndex = 2;
            lblLowStockIcon.Text = "!";
            lblLowStockIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLowStockValue
            // 
            lblLowStockValue.AutoSize = true;
            lblLowStockValue.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblLowStockValue.ForeColor = Color.FromArgb(17, 24, 39);
            lblLowStockValue.Location = new Point(18, 49);
            lblLowStockValue.Name = "lblLowStockValue";
            lblLowStockValue.Size = new Size(45, 36);
            lblLowStockValue.TabIndex = 3;
            lblLowStockValue.Text = "12";
            // 
            // lblLowStockTitle
            // 
            lblLowStockTitle.AutoSize = true;
            lblLowStockTitle.Font = new Font("Segoe UI", 9F);
            lblLowStockTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblLowStockTitle.Location = new Point(20, 20);
            lblLowStockTitle.Name = "lblLowStockTitle";
            lblLowStockTitle.Size = new Size(61, 15);
            lblLowStockTitle.TabIndex = 4;
            lblLowStockTitle.Text = "Low Stock";
            // 
            // pnlCardProducts
            // 
            pnlCardProducts.BackColor = Color.White;
            pnlCardProducts.Controls.Add(lblProductsIcon);
            pnlCardProducts.Controls.Add(lblProductsValue);
            pnlCardProducts.Controls.Add(lblProductsTitle);
            pnlCardProducts.Location = new Point(560, 95);
            pnlCardProducts.Name = "pnlCardProducts";
            pnlCardProducts.Size = new Size(250, 120);
            pnlCardProducts.TabIndex = 4;
            // 
            // lblProductsIcon
            // 
            lblProductsIcon.BackColor = Color.FromArgb(239, 246, 255);
            lblProductsIcon.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblProductsIcon.ForeColor = Color.FromArgb(37, 99, 235);
            lblProductsIcon.Location = new Point(190, 15);
            lblProductsIcon.Name = "lblProductsIcon";
            lblProductsIcon.Size = new Size(40, 40);
            lblProductsIcon.TabIndex = 2;
            lblProductsIcon.Text = "▦";
            lblProductsIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblProductsValue
            // 
            lblProductsValue.AutoSize = true;
            lblProductsValue.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblProductsValue.ForeColor = Color.FromArgb(17, 24, 39);
            lblProductsValue.Location = new Point(18, 49);
            lblProductsValue.Name = "lblProductsValue";
            lblProductsValue.Size = new Size(82, 36);
            lblProductsValue.TabIndex = 3;
            lblProductsValue.Text = "1,245";
            // 
            // lblProductsTitle
            // 
            lblProductsTitle.AutoSize = true;
            lblProductsTitle.Font = new Font("Segoe UI", 9F);
            lblProductsTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblProductsTitle.Location = new Point(20, 20);
            lblProductsTitle.Name = "lblProductsTitle";
            lblProductsTitle.Size = new Size(54, 15);
            lblProductsTitle.TabIndex = 4;
            lblProductsTitle.Text = "Products";
            // 
            // pnlCardOrders
            // 
            pnlCardOrders.BackColor = Color.White;
            pnlCardOrders.Controls.Add(lblOrdersIcon);
            pnlCardOrders.Controls.Add(lblOrdersValue);
            pnlCardOrders.Controls.Add(lblOrdersTitle);
            pnlCardOrders.Location = new Point(295, 95);
            pnlCardOrders.Name = "pnlCardOrders";
            pnlCardOrders.Size = new Size(250, 120);
            pnlCardOrders.TabIndex = 3;
            // 
            // lblOrdersIcon
            // 
            lblOrdersIcon.BackColor = Color.FromArgb(239, 246, 255);
            lblOrdersIcon.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblOrdersIcon.ForeColor = Color.FromArgb(37, 99, 235);
            lblOrdersIcon.Location = new Point(190, 15);
            lblOrdersIcon.Name = "lblOrdersIcon";
            lblOrdersIcon.Size = new Size(40, 40);
            lblOrdersIcon.TabIndex = 2;
            lblOrdersIcon.Text = "▤";
            lblOrdersIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblOrdersValue
            // 
            lblOrdersValue.AutoSize = true;
            lblOrdersValue.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblOrdersValue.ForeColor = Color.FromArgb(17, 24, 39);
            lblOrdersValue.Location = new Point(18, 49);
            lblOrdersValue.Name = "lblOrdersValue";
            lblOrdersValue.Size = new Size(45, 36);
            lblOrdersValue.TabIndex = 3;
            lblOrdersValue.Text = "38";
            // 
            // lblOrdersTitle
            // 
            lblOrdersTitle.AutoSize = true;
            lblOrdersTitle.Font = new Font("Segoe UI", 9F);
            lblOrdersTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblOrdersTitle.Location = new Point(20, 20);
            lblOrdersTitle.Name = "lblOrdersTitle";
            lblOrdersTitle.Size = new Size(85, 15);
            lblOrdersTitle.TabIndex = 4;
            lblOrdersTitle.Text = "Today's Orders";
            // 
            // pnlCardSales
            // 
            pnlCardSales.BackColor = Color.White;
            pnlCardSales.Controls.Add(lblSalesIcon);
            pnlCardSales.Controls.Add(lblSalesValue);
            pnlCardSales.Controls.Add(lblSalesTitle);
            pnlCardSales.Location = new Point(30, 95);
            pnlCardSales.Name = "pnlCardSales";
            pnlCardSales.Size = new Size(250, 120);
            pnlCardSales.TabIndex = 2;
            // 
            // lblSalesIcon
            // 
            lblSalesIcon.BackColor = Color.FromArgb(239, 246, 255);
            lblSalesIcon.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSalesIcon.ForeColor = Color.FromArgb(37, 99, 235);
            lblSalesIcon.Location = new Point(190, 15);
            lblSalesIcon.Name = "lblSalesIcon";
            lblSalesIcon.Size = new Size(40, 40);
            lblSalesIcon.TabIndex = 2;
            lblSalesIcon.Text = "₱";
            lblSalesIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSalesValue
            // 
            lblSalesValue.AutoSize = true;
            lblSalesValue.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblSalesValue.ForeColor = Color.FromArgb(17, 24, 39);
            lblSalesValue.Location = new Point(18, 49);
            lblSalesValue.Name = "lblSalesValue";
            lblSalesValue.Size = new Size(151, 36);
            lblSalesValue.TabIndex = 3;
            lblSalesValue.Text = "₱25,450.00";
            // 
            // lblSalesTitle
            // 
            lblSalesTitle.AutoSize = true;
            lblSalesTitle.Font = new Font("Segoe UI", 9F);
            lblSalesTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSalesTitle.Location = new Point(20, 20);
            lblSalesTitle.Name = "lblSalesTitle";
            lblSalesTitle.Size = new Size(76, 15);
            lblSalesTitle.TabIndex = 4;
            lblSalesTitle.Text = "Today's Sales";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblUserIcon);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(lblDate);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1150, 70);
            pnlHeader.TabIndex = 0;
            // 
            // lblUserIcon
            // 
            lblUserIcon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserIcon.BackColor = Color.FromArgb(37, 99, 235);
            lblUserIcon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUserIcon.ForeColor = Color.White;
            lblUserIcon.Location = new Point(1088, 12);
            lblUserIcon.Name = "lblUserIcon";
            lblUserIcon.Size = new Size(38, 38);
            lblUserIcon.TabIndex = 5;
            lblUserIcon.Text = "A";
            lblUserIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(55, 65, 81);
            lblUser.Location = new Point(1038, 24);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(43, 15);
            lblUser.TabIndex = 4;
            lblUser.Text = "Admin";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 8.5F);
            lblDate.ForeColor = Color.FromArgb(107, 114, 128);
            lblDate.Location = new Point(32, 43);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(0, 15);
            lblDate.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblPageTitle.Location = new Point(30, 14);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(114, 28);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Dashboard";
            // 
            // FrmMainNew
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1380, 823);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            Name = "FrmMainNew";
            Text = "POS System - Dashboard";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlRecentTransactions.ResumeLayout(false);
            pnlRecentTransactions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentTransactions).EndInit();
            pnlQuickActions.ResumeLayout(false);
            pnlQuickActions.PerformLayout();
            pnlSalesOverview.ResumeLayout(false);
            pnlSalesOverview.PerformLayout();
            pnlCardLowStock.ResumeLayout(false);
            pnlCardLowStock.PerformLayout();
            pnlCardProducts.ResumeLayout(false);
            pnlCardProducts.PerformLayout();
            pnlCardOrders.ResumeLayout(false);
            pnlCardOrders.PerformLayout();
            pnlCardSales.ResumeLayout(false);
            pnlCardSales.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Button btnLogout;
        private Button btnSettings;
        private Button btnReports;
        private Button btnSupplierPayment;
        private Button btnCustomerPayment;
        private Label lblPaymentMenu;
        private Button btnReceive;
        private Button btnWarehouse;
        private Label lblInventoryMenu;
        private Button btnSuppliers;
        private Button btnCustomers;
        private Button btnProducts;
        private Label lblSalesMenu;
        private Button btnSales;
        private Button btnDashboard;
        private Panel pnlLogo;
        private Label lblLogoSub;
        private Label lblLogo;
        private Panel pnlMain;
        private Panel pnlContent;
        private Panel pnlRecentTransactions;
        private DataGridView dgvRecentTransactions;
        private Label lblRecentTransactionsTitle;
        private Panel pnlQuickActions;
        private Button btnNewProduct;
        private Button btnNewCustomer;
        private Button btnReceiveStock;
        private Button btnNewSale;
        private Label lblQuickActionsTitle;
        private Panel pnlSalesOverview;
        private Label lblSalesOverviewSub;
        private Label lblSalesOverviewTitle;
        private Panel pnlCardLowStock;
        private Label lblLowStockIcon;
        private Label lblLowStockValue;
        private Label lblLowStockTitle;
        private Panel pnlCardProducts;
        private Label lblProductsIcon;
        private Label lblProductsValue;
        private Label lblProductsTitle;
        private Panel pnlCardOrders;
        private Label lblOrdersIcon;
        private Label lblOrdersValue;
        private Label lblOrdersTitle;
        private Panel pnlCardSales;
        private Label lblSalesIcon;
        private Label lblSalesValue;
        private Label lblSalesTitle;
        private Panel pnlHeader;
        private Label lblDate;
        private Label lblPageTitle;
        private Label lblWelcomeSub;
        private Label lblWelcome;
        private Label lblUserIcon;
        private Label lblUser;
        private Button btnProductCategory;
        private Button btnUnitOfMeasure;
        private Label lblInventoryManagement;
        private Button btnUserList;
    }
}