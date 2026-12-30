
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DineFlow
{
    public partial class DashboardForm : Form
    {
        private Color olive = Color.FromArgb(85, 107, 47);
        private Color lightOlive = Color.FromArgb(230, 236, 218);
        private Color darkGreen = Color.FromArgb(52, 69, 54);
        private Color background = Color.FromArgb(237, 240, 232);

        private Label lblOrders = new Label();
        private Label lblSales = new Label();
        private Label lblCustomers = new Label();
        private Label lblItems = new Label();

        private DataGridView grid = new DataGridView();

        public DashboardForm()
        {
            InitializeComponent();

            BuildDashboard();
            RefreshDashboard();
        }

        // Build Dashboard Design
        private void BuildDashboard()
        {
            this.Text = "DineFlow Dashboard";
            this.BackColor = background;
            this.Font = new Font("Segoe UI", 10);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;

            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 125;
            header.BackColor = background;

            Label title = new Label();
            title.Text = "Dashboard";
            title.Font = new Font("Segoe UI", 27, FontStyle.Bold);
            title.ForeColor = darkGreen;
            title.Location = new Point(25, 15);
            title.AutoSize = true;

            Label welcome = new Label();
            welcome.Text = "Welcome to DineFlow Restaurant Management";
            welcome.Font = new Font("Segoe UI", 11);
            welcome.ForeColor = Color.Gray;
            welcome.Location = new Point(30, 70);
            welcome.AutoSize = true;

            Label slogan = new Label();
            slogan.Text = "Good Food... Good Mood";
            slogan.Font = new Font("Georgia", 15, FontStyle.Italic);
            slogan.ForeColor = olive;
            slogan.Dock = DockStyle.Right;
            slogan.Width = 300;
            slogan.TextAlign = ContentAlignment.MiddleCenter;

            header.Controls.Add(title);
            header.Controls.Add(welcome);
            header.Controls.Add(slogan);

            TableLayoutPanel cards = new TableLayoutPanel();
            cards.Dock = DockStyle.Top;
            cards.Height = 175;
            cards.Padding = new Padding(20);
            cards.ColumnCount = 4;
            cards.RowCount = 1;
            cards.BackColor = background;

            for (int i = 0; i < 4; i++)
            {
                cards.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25));
            }

            cards.Controls.Add(
                CreateCard("Total Orders", "☷", lblOrders), 0, 0);

            cards.Controls.Add(
                CreateCard("Total Sales", "¤", lblSales), 1, 0);

            cards.Controls.Add(
                CreateCard("Customers", "♙", lblCustomers), 2, 0);

            cards.Controls.Add(
                CreateCard("Menu Items", "✦", lblItems), 3, 0);

            Panel ordersPanel = new Panel();
            ordersPanel.Dock = DockStyle.Fill;
            ordersPanel.Padding = new Padding(20, 10, 20, 20);
            ordersPanel.BackColor = background;

            Panel titleBar = new Panel();
            titleBar.Dock = DockStyle.Top;
            titleBar.Height = 52;
            titleBar.BackColor = olive;

            Label recentTitle = new Label();
            recentTitle.Text = "   ◷   Recent Orders";
            recentTitle.ForeColor = Color.White;
            recentTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            recentTitle.Dock = DockStyle.Fill;
            recentTitle.TextAlign = ContentAlignment.MiddleLeft;

            titleBar.Controls.Add(recentTitle);

            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = olive;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            grid.DefaultCellStyle.SelectionBackColor = lightOlive;
            grid.DefaultCellStyle.SelectionForeColor = darkGreen;
            grid.RowTemplate.Height = 35;

            ordersPanel.Controls.Add(grid);
            ordersPanel.Controls.Add(titleBar);

            this.Controls.Add(ordersPanel);
            this.Controls.Add(cards);
            this.Controls.Add(header);
        }

        // Create Statistics Card
        private Panel CreateCard(string title, string symbol, Label value)
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(8);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            Panel accent = new Panel();
            accent.Dock = DockStyle.Left;
            accent.Width = 6;
            accent.BackColor = olive;

            Panel circle = new Panel();
            circle.Size = new Size(75, 75);
            circle.Location = new Point(15, 30);
            circle.BackColor = lightOlive;

            Label icon = new Label();
            icon.Text = symbol;
            icon.Dock = DockStyle.Fill;
            icon.Font = new Font("Segoe UI Symbol", 28);
            icon.ForeColor = olive;
            icon.TextAlign = ContentAlignment.MiddleCenter;

            circle.Controls.Add(icon);

            Label cardTitle = new Label();
            cardTitle.Text = title;
            cardTitle.Location = new Point(105, 30);
            cardTitle.Size = new Size(150, 25);
            cardTitle.Font = new Font("Segoe UI", 10);
            cardTitle.ForeColor = Color.Gray;

            value.Location = new Point(105, 65);
            value.Size = new Size(160, 40);
            value.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            value.ForeColor = darkGreen;
            value.Text = "0";

            card.Controls.Add(accent);
            card.Controls.Add(circle);
            card.Controls.Add(cardTitle);
            card.Controls.Add(value);

            return card;
        }

        // Refresh All Dashboard Data
        public void RefreshDashboard()
        {
            LoadDashboardData();
            LoadRecentOrders();
        }

        // Load Statistics
        private void LoadDashboardData()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(Db.ConnectionString))
                {
                    con.Open();

                    lblOrders.Text =
                        GetValue(con, "SELECT COUNT(*) FROM Orders");

                    lblSales.Text =
                        GetValue(con,
                        "SELECT CAST(ISNULL(SUM(Total), 0) AS INT) FROM Orders")
                        + " EGP";

                    lblCustomers.Text =
                        GetValue(con, "SELECT COUNT(*) FROM Customers");

                    lblItems.Text =
                        GetValue(con, "SELECT COUNT(*) FROM MenuItems");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Could not load dashboard data.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string GetValue(SqlConnection con, string query)
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                return cmd.ExecuteScalar()?.ToString() ?? "0";
            }
        }

        // Load Recent Orders
        private void LoadRecentOrders()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(Db.ConnectionString))
                {
                    string query = @"
                        SELECT TOP 10
                            O.OrderID,
                            ISNULL(C.Name, 'Walk-in Customer') AS Customer,
                            O.OrderType,
                            O.OrderDate,
                            O.Total
                        FROM Orders O
                        LEFT JOIN Customers C
                            ON O.CustomerID = C.CustomerID
                        ORDER BY O.OrderDate DESC";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, con);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    grid.DataSource = table;

                    if (grid.Columns["OrderDate"] != null)
                    {
                        grid.Columns["OrderDate"].DefaultCellStyle.Format =
                            "dd/MM/yyyy HH:mm";
                    }

                    if (grid.Columns["Total"] != null)
                    {
                        grid.Columns["Total"].DefaultCellStyle.Format = "N2";
                    }

                    grid.ClearSelection();
                    grid.CurrentCell = null;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Could not load recent orders.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
