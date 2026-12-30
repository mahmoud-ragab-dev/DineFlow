using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DineFlow
{
    public partial class MainForm : Form
    {
        private AppSettings settings = null!;
        private Panel contentPanel = null!;
        private Form? currentPage;
        private PictureBox? logoPictureBox;

        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=DineFlowDB;Integrated Security=True;TrustServerCertificate=True";

        // THEME COLORS
        private readonly Color primaryColor =
            Color.FromArgb(85, 65, 122);

        private readonly Color darkPurple =
            Color.FromArgb(53, 43, 73);

        private readonly Color buttonColor = Color.White;

        private readonly Color buttonHoverColor =
            Color.FromArgb(230, 230, 235);

        private readonly Color buttonTextColor =
            Color.FromArgb(85, 65, 122);

        private readonly Color backgroundColor =
            Color.FromArgb(242, 244, 246);

        private readonly Color textColor =
            Color.FromArgb(45, 52, 58);

        public MainForm()
        {
            InitializeComponent();

            settings = AppSettings.Load();

            StyleDashboard();
            ConfigureSidebarButtons();
            CreateContentPanel();
            AddLogo();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadDashboard();
            ShowDashboardPage();
        }

        // =========================
        // DASHBOARD STYLE
        // =========================

        private void StyleDashboard()
        {
            Text = settings.RestaurantName +
                   " - Restaurant Management";

            BackColor = backgroundColor;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);
            WindowState = FormWindowState.Maximized;

            pnlSidebar.BackColor = darkPurple;
            pnlMain.BackColor = backgroundColor;

            lblPageTitle.ForeColor = primaryColor;

            StyleLabel(lblTotalOrdersValue);
            StyleLabel(lblTotalSalesValue);
            StyleLabel(lblCustomersValue);
            StyleLabel(lblMenuItemsValue);

            StyleCards();
        }

        private void StyleCards()
        {
            Panel[] cards =
            {
                pnlTotalOrders,
                pnlTotalSales,
                pnlCustomers,
                pnlMenuItems
            };

            foreach (Panel card in cards)
            {
                card.BackColor = Color.White;
                card.BorderStyle = BorderStyle.FixedSingle;
            }

            lblTotalOrders.ForeColor = primaryColor;
            label1.ForeColor = primaryColor;
            lblCustomers.ForeColor = primaryColor;
            lblMenuItems.ForeColor = primaryColor;
        }

        private void StyleLabel(Label lbl)
        {
            lbl.Font = new Font(
                "Segoe UI", 20, FontStyle.Bold);

            lbl.ForeColor = textColor;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
        }

        // =========================
        // SIDEBAR BUTTONS
        // =========================

        private void ConfigureSidebarButtons()
        {
            SetSidebarButton(btnDashboard, "▦", "Dashboard");
            SetSidebarButton(btnMenu, "🍽", "Menu");
            SetSidebarButton(btnOrders, "🛒", "Orders");
            SetSidebarButton(btnStaff, "♟", "Staff");
            SetSidebarButton(btnCustomers, "♙", "Customers");
            SetSidebarButton(btnTables, "▣", "Tables");
            SetSidebarButton(btnReservations, "▦", "Reservations");
            SetSidebarButton(btnReports, "▤", "Reports");
            SetSidebarButton(btnSettings, "⚙", "Settings");

            Button[] buttons =
            {
                btnDashboard,
                btnMenu,
                btnOrders,
                btnStaff,
                btnCustomers,
                btnTables,
                btnReservations,
                btnReports,
                btnSettings
            };

            foreach (Button btn in buttons)
            {
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(12, 0, 0, 0);

                btn.Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold);

                btn.ForeColor = buttonTextColor;
                btn.BackColor = buttonColor;

                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                btn.FlatAppearance.MouseOverBackColor =
                    buttonHoverColor;

                btn.FlatAppearance.MouseDownBackColor =
                    Color.FromArgb(215, 215, 225);

                btn.UseVisualStyleBackColor = false;
                btn.Cursor = Cursors.Hand;
            }
        }

        private void SetSidebarButton(
            Button btn,
            string icon,
            string title)
        {
            btn.Text = icon + "     " + title;
        }

        // =========================
        // SIDEBAR LAYOUT
        // =========================

        private void ArrangeSidebarButtons()
        {
            Button[] buttons =
            {
                btnDashboard,
                btnMenu,
                btnOrders,
                btnStaff,
                btnCustomers,
                btnTables,
                btnReservations,
                btnReports
            };

            int top = 110;
            int spacing = 62;

            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Location =
                    new Point(12, top + (i * spacing));

                buttons[i].Size = new Size(196, 48);

                buttons[i].Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Left |
                    AnchorStyles.Right;
            }

            btnSettings.Location = new Point(
                12, pnlSidebar.ClientSize.Height - 60);

            btnSettings.Size = new Size(196, 45);

            btnSettings.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;
        }

        // =========================
        // LOGO
        // =========================

        private void AddLogo()
        {
            HideOldLogo(this);

            string logoPath = Path.Combine(
                Application.StartupPath,
                "Images",
                "DineFlowLogo.png");

            if (File.Exists(logoPath))
            {
                logoPictureBox = new PictureBox();

                using (Image original = Image.FromFile(logoPath))
                {
                    logoPictureBox.Image = new Bitmap(original);
                }

                logoPictureBox.Name = "logoPictureBox";

                logoPictureBox.SizeMode =
                    PictureBoxSizeMode.Zoom;

                logoPictureBox.BackColor = darkPurple;

                logoPictureBox.Size = new Size(150, 85);

                logoPictureBox.Location = new Point(
                    (pnlSidebar.Width - 150) / 2,
                    10);

                pnlSidebar.Controls.Add(logoPictureBox);
                logoPictureBox.BringToFront();
            }

            ArrangeSidebarButtons();
        }

        private void HideOldLogo(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Label lbl &&
                    lbl.Name == "lblLogo")
                {
                    lbl.Visible = false;
                }

                if (control.HasChildren)
                {
                    HideOldLogo(control);
                }
            }
        }

        // =========================
        // CONTENT PANEL
        // =========================

        private void CreateContentPanel()
        {
            contentPanel = new Panel();

            contentPanel.Name = "contentPanel";
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = backgroundColor;

            pnlMain.Controls.Add(contentPanel);

            contentPanel.BringToFront();
            contentPanel.Visible = false;
        }

        // =========================
        // PAGE NAVIGATION
        // =========================

        private void ShowPage(Form page, string title)
        {
            if (currentPage != null)
            {
                currentPage.Close();
                currentPage.Dispose();
                currentPage = null;
            }

            lblPageTitle.Text = title;

            contentPanel.Controls.Clear();

            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;

            contentPanel.Controls.Add(page);

            currentPage = page;

            contentPanel.Visible = true;
            contentPanel.BringToFront();

            page.Show();
        }

        private void ShowDashboardPage()
        {
            if (currentPage != null)
            {
                currentPage.Close();
                currentPage.Dispose();
                currentPage = null;
            }

            contentPanel.Controls.Clear();
            contentPanel.Visible = false;

            lblPageTitle.Text = "Dashboard";

            LoadDashboard();
            LoadRecentOrders();

            lblPageTitle.BringToFront();
            pnlTotalOrders.BringToFront();
            pnlTotalSales.BringToFront();
            pnlCustomers.BringToFront();
            pnlMenuItems.BringToFront();
            pnlRecentOrders.BringToFront();
        }

        // =========================
        // DASHBOARD DATA
        // =========================

        private void LoadDashboard()
        {
            try
            {
                lblTotalOrdersValue.Text =
                    GetValue("SELECT COUNT(*) FROM Orders").ToString();

                object sales = GetValue(
                    "SELECT ISNULL(SUM(Total), 0) FROM Orders");

                decimal totalSales = Convert.ToDecimal(sales);

                lblTotalSalesValue.Text =
                    totalSales.ToString("N2") + " EGP";

                lblCustomersValue.Text =
                    GetValue("SELECT COUNT(*) FROM Customers").ToString();

                lblMenuItemsValue.Text =
                    GetValue("SELECT COUNT(*) FROM MenuItems").ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading dashboard data:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private object GetValue(string query)
        {
            using (SqlConnection con =
                   new SqlConnection(connectionString))
            {
                using (SqlCommand cmd =
                       new SqlCommand(query, con))
                {
                    con.Open();

                    object result = cmd.ExecuteScalar();

                    return result ?? 0;
                }
            }
        }

        // =========================
        // RECENT ORDERS
        // =========================

        private void LoadRecentOrders()
        {
            try
            {
                using (SqlConnection con =
                       new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT
                            o.OrderID,
                            ISNULL(c.Name, 'Walk-in') AS Customer,
                            ISNULL(s.FullName, 'N/A') AS Staff,
                            o.OrderType,
                            o.OrderDate,
                            o.Total
                        FROM Orders o
                        LEFT JOIN Customers c
                            ON o.CustomerID = c.CustomerID
                        LEFT JOIN Staff s
                            ON o.StaffID = s.StaffID
                        ORDER BY o.OrderDate DESC";

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        dgvRecentOrders.DataSource = dt;
                    }
                }

                if (dgvRecentOrders.Columns.Contains("OrderID"))
                {
                    dgvRecentOrders.Columns["OrderID"].HeaderText =
                        "Order ID";
                }

                if (dgvRecentOrders.Columns.Contains("Customer"))
                {
                    dgvRecentOrders.Columns["Customer"].HeaderText =
                        "Customer";
                }

                if (dgvRecentOrders.Columns.Contains("Staff"))
                {
                    dgvRecentOrders.Columns["Staff"].HeaderText =
                        "Staff";
                }

                if (dgvRecentOrders.Columns.Contains("OrderType"))
                {
                    dgvRecentOrders.Columns["OrderType"].HeaderText =
                        "Order Type";
                }

                if (dgvRecentOrders.Columns.Contains("OrderDate"))
                {
                    dgvRecentOrders.Columns["OrderDate"].HeaderText =
                        "Order Date";

                    dgvRecentOrders.Columns["OrderDate"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }

                if (dgvRecentOrders.Columns.Contains("Total"))
                {
                    dgvRecentOrders.Columns["Total"].HeaderText =
                        "Total (EGP)";

                    dgvRecentOrders.Columns["Total"]
                        .DefaultCellStyle.Format = "N2";
                }

                dgvRecentOrders.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvRecentOrders.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading orders:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================
        // BUTTON EVENTS
        // =========================

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowDashboardPage();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            ShowPage(new MenuItemsForm(), "Menu");
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            ShowPage(new OrdersForm(), "Orders");
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            ShowPage(new StaffForm(), "Staff");
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            ShowPage(new CustomersForm(), "Customers");
        }

        private void btnTables_Click(object sender, EventArgs e)
        {
            ShowPage(new TablesForm(), "Tables");
        }

        private void btnReservations_Click(object sender, EventArgs e)
        {
            ShowPage(new ReservationsForm(), "Reservations");
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ShowPage(new ReportsForm(), "Reports");
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            ShowPage(new SettingsForm(), "Settings");
        }
    }
}