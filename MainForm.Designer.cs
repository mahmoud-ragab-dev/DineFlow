
namespace DineFlow
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlMain;

        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblPageTitle;

        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Button btnOrders;
        private System.Windows.Forms.Button btnStaff;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnTables;
        private System.Windows.Forms.Button btnReservations;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnSettings;

        private System.Windows.Forms.Panel pnlTotalOrders;
        private System.Windows.Forms.Panel pnlTotalSales;
        private System.Windows.Forms.Panel pnlCustomers;
        private System.Windows.Forms.Panel pnlMenuItems;
        private System.Windows.Forms.Panel pnlRecentOrders;

        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Label lblTotalOrdersValue;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalSalesValue;

        private System.Windows.Forms.Label lblCustomers;
        private System.Windows.Forms.Label lblCustomersValue;

        private System.Windows.Forms.Label lblMenuItems;
        private System.Windows.Forms.Label lblMenuItemsValue;

        private System.Windows.Forms.Label lblRecentOrders;
        private System.Windows.Forms.DataGridView dgvRecentOrders;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            lblLogo = new Label();
            btnDashboard = new Button();
            btnMenu = new Button();
            btnOrders = new Button();
            btnStaff = new Button();
            btnCustomers = new Button();
            btnTables = new Button();
            btnReservations = new Button();
            btnReports = new Button();
            btnSettings = new Button();
            pnlMain = new Panel();
            lblPageTitle = new Label();
            pnlTotalOrders = new Panel();
            lblTotalOrders = new Label();
            lblTotalOrdersValue = new Label();
            pnlTotalSales = new Panel();
            label1 = new Label();
            lblTotalSalesValue = new Label();
            pnlCustomers = new Panel();
            lblCustomers = new Label();
            lblCustomersValue = new Label();
            pnlMenuItems = new Panel();
            lblMenuItems = new Label();
            lblMenuItemsValue = new Label();
            pnlRecentOrders = new Panel();
            lblRecentOrders = new Label();
            dgvRecentOrders = new DataGridView();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlTotalOrders.SuspendLayout();
            pnlTotalSales.SuspendLayout();
            pnlCustomers.SuspendLayout();
            pnlMenuItems.SuspendLayout();
            pnlRecentOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentOrders).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(53, 43, 73);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(btnMenu);
            pnlSidebar.Controls.Add(btnOrders);
            pnlSidebar.Controls.Add(btnStaff);
            pnlSidebar.Controls.Add(btnCustomers);
            pnlSidebar.Controls.Add(btnTables);
            pnlSidebar.Controls.Add(btnReservations);
            pnlSidebar.Controls.Add(btnReports);
            pnlSidebar.Controls.Add(btnSettings);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(220, 750);
            pnlSidebar.TabIndex = 1;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(25, 15);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(170, 55);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "DineFlow";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDashboard
            // 
            btnDashboard.Location = new Point(0, 0);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(75, 23);
            btnDashboard.TabIndex = 1;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnMenu
            // 
            btnMenu.Location = new Point(0, 0);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(75, 23);
            btnMenu.TabIndex = 2;
            btnMenu.Click += btnMenu_Click;
            // 
            // btnOrders
            // 
            btnOrders.Location = new Point(0, 0);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(75, 23);
            btnOrders.TabIndex = 3;
            btnOrders.Click += btnOrders_Click;
            // 
            // btnStaff
            // 
            btnStaff.Location = new Point(0, 0);
            btnStaff.Name = "btnStaff";
            btnStaff.Size = new Size(75, 23);
            btnStaff.TabIndex = 4;
            btnStaff.Click += btnStaff_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.Location = new Point(0, 0);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(75, 23);
            btnCustomers.TabIndex = 5;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnTables
            // 
            btnTables.Location = new Point(0, 0);
            btnTables.Name = "btnTables";
            btnTables.Size = new Size(75, 23);
            btnTables.TabIndex = 6;
            btnTables.Click += btnTables_Click;
            // 
            // btnReservations
            // 
            btnReservations.Location = new Point(0, 0);
            btnReservations.Name = "btnReservations";
            btnReservations.Size = new Size(75, 23);
            btnReservations.TabIndex = 7;
            btnReservations.Click += btnReservations_Click;
            // 
            // btnReports
            // 
            btnReports.Location = new Point(0, 0);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(75, 23);
            btnReports.TabIndex = 8;
            btnReports.Click += btnReports_Click;
            // 
            // btnSettings
            // 
            btnSettings.Location = new Point(0, 0);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(75, 23);
            btnSettings.TabIndex = 9;
            btnSettings.Click += btnSettings_Click;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(242, 244, 246);
            pnlMain.Controls.Add(lblPageTitle);
            pnlMain.Controls.Add(pnlTotalOrders);
            pnlMain.Controls.Add(pnlTotalSales);
            pnlMain.Controls.Add(pnlCustomers);
            pnlMain.Controls.Add(pnlMenuItems);
            pnlMain.Controls.Add(pnlRecentOrders);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(220, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(980, 750);
            pnlMain.TabIndex = 0;
            pnlMain.Resize += pnlMain_Resize;
            // 
            // lblPageTitle
            // 
            lblPageTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(85, 65, 122);
            lblPageTitle.Location = new Point(25, 20);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(500, 50);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Dashboard";
            // 
            // pnlTotalOrders
            // 
            pnlTotalOrders.Controls.Add(lblTotalOrders);
            pnlTotalOrders.Controls.Add(lblTotalOrdersValue);
            pnlTotalOrders.Location = new Point(0, 0);
            pnlTotalOrders.Name = "pnlTotalOrders";
            pnlTotalOrders.Size = new Size(200, 100);
            pnlTotalOrders.TabIndex = 1;
            // 
            // lblTotalOrders
            // 
            lblTotalOrders.Location = new Point(0, 0);
            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Size = new Size(100, 23);
            lblTotalOrders.TabIndex = 0;
            // 
            // lblTotalOrdersValue
            // 
            lblTotalOrdersValue.Location = new Point(0, 0);
            lblTotalOrdersValue.Name = "lblTotalOrdersValue";
            lblTotalOrdersValue.Size = new Size(100, 23);
            lblTotalOrdersValue.TabIndex = 1;
            // 
            // pnlTotalSales
            // 
            pnlTotalSales.Controls.Add(label1);
            pnlTotalSales.Controls.Add(lblTotalSalesValue);
            pnlTotalSales.Location = new Point(0, 0);
            pnlTotalSales.Name = "pnlTotalSales";
            pnlTotalSales.Size = new Size(200, 100);
            pnlTotalSales.TabIndex = 2;
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            // 
            // lblTotalSalesValue
            // 
            lblTotalSalesValue.Location = new Point(0, 0);
            lblTotalSalesValue.Name = "lblTotalSalesValue";
            lblTotalSalesValue.Size = new Size(100, 23);
            lblTotalSalesValue.TabIndex = 1;
            // 
            // pnlCustomers
            // 
            pnlCustomers.Controls.Add(lblCustomers);
            pnlCustomers.Controls.Add(lblCustomersValue);
            pnlCustomers.Location = new Point(0, 0);
            pnlCustomers.Name = "pnlCustomers";
            pnlCustomers.Size = new Size(200, 100);
            pnlCustomers.TabIndex = 3;
            // 
            // lblCustomers
            // 
            lblCustomers.Location = new Point(0, 0);
            lblCustomers.Name = "lblCustomers";
            lblCustomers.Size = new Size(100, 23);
            lblCustomers.TabIndex = 0;
            // 
            // lblCustomersValue
            // 
            lblCustomersValue.Location = new Point(0, 0);
            lblCustomersValue.Name = "lblCustomersValue";
            lblCustomersValue.Size = new Size(100, 23);
            lblCustomersValue.TabIndex = 1;
            // 
            // pnlMenuItems
            // 
            pnlMenuItems.Controls.Add(lblMenuItems);
            pnlMenuItems.Controls.Add(lblMenuItemsValue);
            pnlMenuItems.Location = new Point(0, 0);
            pnlMenuItems.Name = "pnlMenuItems";
            pnlMenuItems.Size = new Size(200, 100);
            pnlMenuItems.TabIndex = 4;
            // 
            // lblMenuItems
            // 
            lblMenuItems.Location = new Point(0, 0);
            lblMenuItems.Name = "lblMenuItems";
            lblMenuItems.Size = new Size(100, 23);
            lblMenuItems.TabIndex = 0;
            // 
            // lblMenuItemsValue
            // 
            lblMenuItemsValue.Location = new Point(0, 0);
            lblMenuItemsValue.Name = "lblMenuItemsValue";
            lblMenuItemsValue.Size = new Size(100, 23);
            lblMenuItemsValue.TabIndex = 1;
            // 
            // pnlRecentOrders
            // 
            pnlRecentOrders.BackColor = Color.White;
            pnlRecentOrders.BorderStyle = BorderStyle.FixedSingle;
            pnlRecentOrders.Controls.Add(lblRecentOrders);
            pnlRecentOrders.Controls.Add(dgvRecentOrders);
            pnlRecentOrders.Location = new Point(0, 0);
            pnlRecentOrders.Name = "pnlRecentOrders";
            pnlRecentOrders.Size = new Size(200, 100);
            pnlRecentOrders.TabIndex = 5;
            // 
            // lblRecentOrders
            // 
            lblRecentOrders.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblRecentOrders.ForeColor = Color.FromArgb(85, 65, 122);
            lblRecentOrders.Location = new Point(18, 12);
            lblRecentOrders.Name = "lblRecentOrders";
            lblRecentOrders.Size = new Size(350, 40);
            lblRecentOrders.TabIndex = 0;
            lblRecentOrders.Text = "Recent Orders";
            // 
            // dgvRecentOrders
            // 
            dgvRecentOrders.AllowUserToAddRows = false;
            dgvRecentOrders.AllowUserToDeleteRows = false;
            dgvRecentOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentOrders.BackgroundColor = Color.White;
            dgvRecentOrders.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(85, 65, 122);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRecentOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecentOrders.ColumnHeadersHeight = 42;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(45, 52, 58);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(225, 218, 238);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(53, 43, 73);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRecentOrders.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRecentOrders.EnableHeadersVisualStyles = false;
            dgvRecentOrders.GridColor = Color.FromArgb(230, 230, 235);
            dgvRecentOrders.Location = new Point(0, 0);
            dgvRecentOrders.MultiSelect = false;
            dgvRecentOrders.Name = "dgvRecentOrders";
            dgvRecentOrders.ReadOnly = true;
            dgvRecentOrders.RowHeadersVisible = false;
            dgvRecentOrders.RowHeadersWidth = 51;
            dgvRecentOrders.RowTemplate.Height = 38;
            dgvRecentOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentOrders.Size = new Size(240, 150);
            dgvRecentOrders.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 750);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1000, 650);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DineFlow - Restaurant Management";
            Load += MainForm_Load;
            pnlSidebar.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlTotalOrders.ResumeLayout(false);
            pnlTotalSales.ResumeLayout(false);
            pnlCustomers.ResumeLayout(false);
            pnlMenuItems.ResumeLayout(false);
            pnlRecentOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentOrders).EndInit();
            ResumeLayout(false);
        }

        // BUTTON DESIGN
        private void ConfigureButton(
            System.Windows.Forms.Button button,
            string text,
            int top,
            string controlName)
        {
            button.Text = text;
            button.Name = controlName;

            button.Location =
                new System.Drawing.Point(12, top);

            button.Size =
                new System.Drawing.Size(196, 48);

            button.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            button.ForeColor =
                System.Drawing.Color.FromArgb(85, 65, 122);

            button.BackColor =
                System.Drawing.Color.White;

            button.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(230, 230, 235);

            button.FlatAppearance.MouseDownBackColor =
                System.Drawing.Color.FromArgb(215, 215, 225);

            button.UseVisualStyleBackColor = false;

            button.Cursor =
                System.Windows.Forms.Cursors.Hand;
        }

        // CARD DESIGN
        private void ConfigureCard(
            System.Windows.Forms.Panel panel,
            string controlName)
        {
            panel.Name = controlName;

            panel.BackColor =
                System.Drawing.Color.White;

            panel.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
        }

        // CARD TITLE
        private void ConfigureCardLabel(
            System.Windows.Forms.Label label,
            string text)
        {
            label.Text = text;

            label.Font = new System.Drawing.Font(
                "Segoe UI", 13F, System.Drawing.FontStyle.Bold);

            label.ForeColor =
                System.Drawing.Color.FromArgb(85, 65, 122);

            label.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;
        }

        // CARD VALUE
        private void ConfigureValueLabel(
            System.Windows.Forms.Label label)
        {
            label.Text = "0";

            label.Font = new System.Drawing.Font(
                "Segoe UI", 22F, System.Drawing.FontStyle.Bold);

            label.ForeColor =
                System.Drawing.Color.FromArgb(53, 43, 73);

            label.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;
        }

        // RESPONSIVE LAYOUT
        private void pnlMain_Resize(object sender, System.EventArgs e)
        {
            LayoutDashboard();
        }

        private void LayoutDashboard()
        {
            if (pnlMain == null ||
                pnlTotalOrders == null ||
                pnlRecentOrders == null ||
                dgvRecentOrders == null)
            {
                return;
            }

            int mainWidth = pnlMain.ClientSize.Width;
            int mainHeight = pnlMain.ClientSize.Height;

            int sideMargin = 25;
            int gap = 18;

            // CARD ROW
            int availableWidth = mainWidth - (sideMargin * 2);

            int cardWidth = (availableWidth - (gap * 3)) / 4;

            int cardTop = 95;
            int cardHeight = 145;

            int[] cardPositions =
            {
                sideMargin,
                sideMargin + cardWidth + gap,
                sideMargin + (cardWidth + gap) * 2,
                sideMargin + (cardWidth + gap) * 3
            };

            System.Windows.Forms.Panel[] cards =
            {
                pnlTotalOrders,
                pnlTotalSales,
                pnlCustomers,
                pnlMenuItems
            };

            System.Windows.Forms.Label[] titles =
            {
                lblTotalOrders,
                label1,
                lblCustomers,
                lblMenuItems
            };

            System.Windows.Forms.Label[] values =
            {
                lblTotalOrdersValue,
                lblTotalSalesValue,
                lblCustomersValue,
                lblMenuItemsValue
            };

            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Location =
                    new System.Drawing.Point(
                        cardPositions[i], cardTop);

                cards[i].Size =
                    new System.Drawing.Size(
                        cardWidth, cardHeight);

                titles[i].Location =
                    new System.Drawing.Point(5, 20);

                titles[i].Size =
                    new System.Drawing.Size(
                        cardWidth - 10, 40);

                values[i].Location =
                    new System.Drawing.Point(5, 70);

                values[i].Size =
                    new System.Drawing.Size(
                        cardWidth - 10, 60);
            }

            // RECENT ORDERS FILLS REMAINING SPACE
            int recentTop = cardTop + cardHeight + 25;
            int recentHeight = mainHeight - recentTop - 25;

            pnlRecentOrders.Location =
                new System.Drawing.Point(
                    sideMargin, recentTop);

            pnlRecentOrders.Size =
                new System.Drawing.Size(
                    availableWidth,
                    Math.Max(150, recentHeight));

            // GRID FILLS RECENT ORDERS PANEL
            lblRecentOrders.Location =
                new System.Drawing.Point(18, 12);

            lblRecentOrders.Size =
                new System.Drawing.Size(
                    availableWidth - 40, 40);

            dgvRecentOrders.Location =
                new System.Drawing.Point(15, 60);

            dgvRecentOrders.Size =
                new System.Drawing.Size(
                    Math.Max(100, availableWidth - 32),
                    Math.Max(80, recentHeight - 75));
        }
    }
}
