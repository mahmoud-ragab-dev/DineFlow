using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DineFlow
{
    public partial class ReportsForm : Form
    {
        private DateTimePicker dtpFrom = new DateTimePicker();
        private DateTimePicker dtpTo = new DateTimePicker();

        private Label lblOrdersValue = new Label();
        private Label lblSalesValue = new Label();

        private DataGridView grid = new DataGridView();

        private readonly Color primaryColor =
            Color.FromArgb(85, 65, 122);

        private readonly Color darkPurple =
            Color.FromArgb(53, 43, 73);

        private readonly Color background =
            Color.FromArgb(242, 244, 246);

        private readonly Color darkGray =
            Color.FromArgb(69, 75, 80);

        public ReportsForm()
        {
            InitializeComponent();
            BuildForm();
            LoadReports();
        }

        private void BuildForm()
        {
            Text = "DineFlow - Reports";
            BackColor = background;
            Font = new Font("Segoe UI", 10);
            MinimumSize = new Size(900, 600);
            Size = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label()
            {
                Text = "Sales Reports",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = darkPurple,
                Location = new Point(30, 25),
                AutoSize = true
            };

            Label subtitle = new Label()
            {
                Text = "Track your restaurant sales and orders",
                Font = new Font("Segoe UI", 10),
                ForeColor = darkGray,
                Location = new Point(33, 68),
                AutoSize = true
            };

            Label lblFrom = new Label()
            {
                Text = "From Date",
                Location = new Point(35, 120),
                AutoSize = true,
                ForeColor = darkPurple,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Value = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            dtpFrom.Location = new Point(35, 145);
            dtpFrom.Size = new Size(150, 32);
            dtpFrom.Font = new Font("Segoe UI", 10);

            Label lblTo = new Label()
            {
                Text = "To Date",
                Location = new Point(210, 120),
                AutoSize = true,
                ForeColor = darkPurple,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Value = DateTime.Today;
            dtpTo.Location = new Point(210, 145);
            dtpTo.Size = new Size(150, 32);
            dtpTo.Font = new Font("Segoe UI", 10);

            Button btnFilter = new Button()
            {
                Text = "Show Report",
                Location = new Point(390, 143),
                Size = new Size(140, 36)
            };

            StyleButton(btnFilter, primaryColor);
            btnFilter.Click += (s, e) => LoadReports();

            Panel ordersCard = CreateCard(
                "TOTAL ORDERS",
                lblOrdersValue,
                35);

            Panel salesCard = CreateCard(
                "TOTAL SALES",
                lblSalesValue,
                370);

            Label gridTitle = new Label()
            {
                Text = "Orders Details",
                Location = new Point(35, 285),
                AutoSize = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = darkPurple
            };

            // Data Grid
            grid.Location = new Point(35, 325);
            grid.Size = new Size(950, 290);

            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;

            grid.GridColor = Color.FromArgb(230, 230, 230);

            grid.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                darkPurple;

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                darkPurple;

            grid.ColumnHeadersHeight = 42;

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            grid.DefaultCellStyle.ForeColor = darkGray;

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(225, 220, 235);

            grid.DefaultCellStyle.SelectionForeColor =
                darkPurple;

            grid.DefaultCellStyle.Padding = new Padding(5);

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(246, 246, 249);

            grid.RowTemplate.Height = 38;

            // Add Controls
            Controls.Add(title);
            Controls.Add(subtitle);

            Controls.Add(lblFrom);
            Controls.Add(dtpFrom);

            Controls.Add(lblTo);
            Controls.Add(dtpTo);

            Controls.Add(btnFilter);

            Controls.Add(ordersCard);
            Controls.Add(salesCard);

            Controls.Add(gridTitle);
            Controls.Add(grid);
        }

        private void StyleButton(Button btn, Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold);

            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Padding = new Padding(0);
            btn.Margin = new Padding(0);

            btn.UseVisualStyleBackColor = false;
            btn.Cursor = Cursors.Hand;
        }

        private Panel CreateCard(
            string title,
            Label valueLabel,
            int x)
        {
            Panel card = new Panel()
            {
                Location = new Point(x, 205),
                Size = new Size(300, 65),
                BackColor = Color.White
            };

            Label lblTitle = new Label()
            {
                Text = title,
                Location = new Point(15, 10),
                AutoSize = true,
                ForeColor = darkGray,
                Font = new Font(
                    "Segoe UI", 9, FontStyle.Bold)
            };

            valueLabel.Location = new Point(150, 12);
            valueLabel.Size = new Size(140, 40);

            valueLabel.Font = new Font(
                "Segoe UI", 17, FontStyle.Bold);

            valueLabel.ForeColor = primaryColor;

            valueLabel.TextAlign =
                ContentAlignment.MiddleRight;

            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);

            return card;
        }

        private void LoadReports()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show(
                    "Start date cannot be after end date.",
                    "Invalid Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(Db.ConnectionString))
                {
                    con.Open();

                    DateTime startDate = dtpFrom.Value.Date;
                    DateTime endDate =
                        dtpTo.Value.Date.AddDays(1);

                    string summaryQuery = @"
                        SELECT
                            COUNT(*) AS TotalOrders,
                            ISNULL(SUM(Total), 0) AS TotalSales
                        FROM Orders
                        WHERE OrderDate >= @StartDate
                        AND OrderDate < @EndDate";

                    using (SqlCommand cmd =
                        new SqlCommand(summaryQuery, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@StartDate", startDate);

                        cmd.Parameters.AddWithValue(
                            "@EndDate", endDate);

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblOrdersValue.Text =
                                    reader["TotalOrders"].ToString();

                                decimal sales =
                                    Convert.ToDecimal(
                                        reader["TotalSales"]);

                                lblSalesValue.Text =
                                    sales.ToString("N2") + " EGP";
                            }
                        }
                    }

                    string reportQuery = @"
                        SELECT
                            o.OrderID,
                            ISNULL(c.Name, 'Walk-in Customer') AS Customer,
                            o.OrderType,
                            o.OrderDate,
                            o.Total
                        FROM Orders o
                        LEFT JOIN Customers c
                            ON o.CustomerID = c.CustomerID
                        WHERE o.OrderDate >= @StartDate
                        AND o.OrderDate < @EndDate
                        ORDER BY o.OrderDate DESC";

                    using (SqlCommand cmd =
                        new SqlCommand(reportQuery, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@StartDate", startDate);

                        cmd.Parameters.AddWithValue(
                            "@EndDate", endDate);

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd))
                        {
                            DataTable table = new DataTable();

                            adapter.Fill(table);

                            grid.DataSource = table;
                        }
                    }

                    if (grid.Columns["OrderDate"] != null)
                    {
                        grid.Columns["OrderDate"]
                            .DefaultCellStyle.Format =
                            "dd/MM/yyyy hh:mm tt";
                    }

                    if (grid.Columns["Total"] != null)
                    {
                        grid.Columns["Total"]
                            .DefaultCellStyle.Format = "N2";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading reports:\n" + ex.Message,
                    "Reports Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}