using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DineFlow
{
    public partial class CustomersForm : Form
    {
        private DataGridView grid = new DataGridView();

        private TextBox txtName = new TextBox();
        private TextBox txtPhone = new TextBox();
        private TextBox txtSearch = new TextBox();

        private Button btnAdd = new Button();
        private Button btnUpdate = new Button();
        private Button btnDelete = new Button();
        private Button btnClear = new Button();

        private readonly Color primaryColor =
            Color.FromArgb(85, 65, 122);

        private readonly Color darkPurple =
            Color.FromArgb(53, 43, 73);

        private readonly Color background =
            Color.FromArgb(242, 244, 246);

        private readonly Color darkGray =
            Color.FromArgb(69, 75, 80);

        public CustomersForm()
        {
            BuildForm();
            LoadCustomers();
        }

        private void BuildForm()
        {
            Text = "Customer Management";
            Size = new Size(1000, 650);
            MinimumSize = new Size(850, 550);
            StartPosition = FormStartPosition.CenterScreen;

            BackColor = background;
            Font = new Font("Segoe UI", 10);

            Label lblTitle = new Label();
            lblTitle.Text = "Customer Management";
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.ForeColor = darkPurple;
            lblTitle.Location = new Point(25, 20);
            lblTitle.AutoSize = true;

            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Manage customer information and records";
            lblSubtitle.Font = new Font("Segoe UI", 10);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(30, 68);
            lblSubtitle.AutoSize = true;

            Label lblName = new Label();
            lblName.Text = "Customer Name";
            lblName.Location = new Point(30, 125);
            lblName.AutoSize = true;
            lblName.ForeColor = darkPurple;
            lblName.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            txtName.Location = new Point(160, 122);
            txtName.Width = 220;
            StyleTextBox(txtName);

            Label lblPhone = new Label();
            lblPhone.Text = "Phone";
            lblPhone.Location = new Point(420, 125);
            lblPhone.AutoSize = true;
            lblPhone.ForeColor = darkPurple;
            lblPhone.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            txtPhone.Location = new Point(490, 122);
            txtPhone.Width = 220;
            StyleTextBox(txtPhone);

            Label lblSearch = new Label();
            lblSearch.Text = "Search";
            lblSearch.Location = new Point(30, 180);
            lblSearch.AutoSize = true;
            lblSearch.ForeColor = darkPurple;
            lblSearch.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            txtSearch.Location = new Point(160, 177);
            txtSearch.Width = 300;
            StyleTextBox(txtSearch);

            txtSearch.TextChanged += (s, e) =>
                LoadCustomers();

            StyleButton(btnAdd, "Add", primaryColor);
            btnAdd.Location = new Point(30, 235);
            btnAdd.Click += btnAdd_Click;

            StyleButton(btnUpdate, "Update", darkPurple);
            btnUpdate.Location = new Point(135, 235);
            btnUpdate.Click += btnUpdate_Click;

            StyleButton(btnDelete, "Delete",
                Color.FromArgb(170, 65, 65));
            btnDelete.Location = new Point(240, 235);
            btnDelete.Click += btnDelete_Click;

            StyleButton(btnClear, "Clear", darkGray);
            btnClear.Location = new Point(345, 235);
            btnClear.Click += btnClear_Click;

            grid.Location = new Point(30, 300);
            grid.Size = new Size(920, 290);

            grid.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;

            grid.RowTemplate.Height = 38;
            grid.ColumnHeadersHeight = 42;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                darkPurple;

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            grid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = darkGray;

            grid.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(247, 246, 250);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(225, 218, 238);

            grid.DefaultCellStyle.SelectionForeColor =
                darkPurple;

            grid.CellClick += grid_CellClick;

            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);

            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);

            Controls.Add(grid);
        }

        private void StyleTextBox(TextBox txt)
        {
            txt.Font = new Font("Segoe UI", 10);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Color.White;
            txt.ForeColor = darkGray;
        }

        private void StyleButton(
            Button btn,
            string text,
            Color color)
        {
            btn.Text = text;
            btn.Size = new Size(95, 38);

            btn.BackColor = color;
            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Padding = new Padding(0);
            btn.Margin = new Padding(0);

            btn.Cursor = Cursors.Hand;
        }

        private void LoadCustomers()
        {
            try
            {
                using var con =
                    new SqlConnection(Db.ConnectionString);

                con.Open();

                string query = @"
                    SELECT CustomerID, Name, Phone
                    FROM Customers
                    WHERE Name LIKE @Search
                    OR Phone LIKE @Search
                    ORDER BY CustomerID";

                using var cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Search",
                    "%" + txtSearch.Text + "%"
                );

                DataTable dt = new DataTable();

                using var adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);

                grid.DataSource = dt;

                if (grid.Columns.Contains("CustomerID"))
                {
                    grid.Columns["CustomerID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load customers.\n" + ex.Message
                );
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Enter customer name.");
                return;
            }

            try
            {
                using var con =
                    new SqlConnection(Db.ConnectionString);

                con.Open();

                string query = @"
                    INSERT INTO Customers (Name, Phone)
                    VALUES (@Name, @Phone)";

                using var cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Name", txtName.Text.Trim()
                );

                cmd.Parameters.AddWithValue(
                    "@Phone", txtPhone.Text.Trim()
                );

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Customer added successfully."
                );

                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show(
                    "Select a customer first."
                );
                return;
            }

            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Enter customer name.");
                return;
            }

            int id = Convert.ToInt32(
                grid.CurrentRow.Cells["CustomerID"].Value
            );

            try
            {
                using var con =
                    new SqlConnection(Db.ConnectionString);

                con.Open();

                string query = @"
                    UPDATE Customers
                    SET Name = @Name,
                        Phone = @Phone
                    WHERE CustomerID = @ID";

                using var cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Name", txtName.Text.Trim()
                );

                cmd.Parameters.AddWithValue(
                    "@Phone", txtPhone.Text.Trim()
                );

                cmd.Parameters.AddWithValue("@ID", id);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Customer updated successfully."
                );

                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show(
                    "Select a customer first."
                );
                return;
            }

            int id = Convert.ToInt32(
                grid.CurrentRow.Cells["CustomerID"].Value
            );

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this customer?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                using var con =
                    new SqlConnection(Db.ConnectionString);

                con.Open();

                string query = @"
                    DELETE FROM Customers
                    WHERE CustomerID = @ID";

                using var cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ID", id);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Customer deleted successfully."
                );

                ClearFields();
                LoadCustomers();
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Cannot delete this customer because the customer "
                    + "is linked to existing orders."
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void grid_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            txtName.Text =
                row.Cells["Name"].Value?.ToString() ?? "";

            txtPhone.Text =
                row.Cells["Phone"].Value?.ToString() ?? "";
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtPhone.Clear();

            grid.ClearSelection();
        }
    }
}