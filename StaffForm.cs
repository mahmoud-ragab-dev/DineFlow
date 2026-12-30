using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DineFlow
{
    public partial class StaffForm : Form
    {
        private DataGridView grid = new DataGridView();

        private TextBox txtName = new TextBox();
        private TextBox txtRole = new TextBox();
        private TextBox txtPhone = new TextBox();
        private TextBox txtSearch = new TextBox();

        private DateTimePicker dateHire = new DateTimePicker();

        private Button btnAdd = new Button();
        private Button btnUpdate = new Button();
        private Button btnDelete = new Button();
        private Button btnClear = new Button();

        private readonly Color primaryColor =
            Color.FromArgb(85, 65, 122);

        private readonly Color darkPurple =
            Color.FromArgb(53, 43, 73);

        private readonly Color backgroundColor =
            Color.FromArgb(242, 244, 246);

        public StaffForm()
        {
            BuildForm();
            LoadStaff();
        }

        private void BuildForm()
        {
            Text = "Staff Management";
            Size = new Size(950, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = backgroundColor;
            Font = new Font("Arial", 10);

            Label lblTitle = new Label();
            lblTitle.Text = "Staff Management";
            lblTitle.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTitle.ForeColor = darkPurple;
            lblTitle.Location = new Point(20, 20);
            lblTitle.AutoSize = true;

            Label lblName = new Label();
            lblName.Text = "Full Name";
            lblName.Location = new Point(20, 80);
            lblName.AutoSize = true;

            txtName.Location = new Point(120, 78);
            txtName.Width = 180;

            Label lblRole = new Label();
            lblRole.Text = "Role";
            lblRole.Location = new Point(330, 80);
            lblRole.AutoSize = true;

            txtRole.Location = new Point(380, 78);
            txtRole.Width = 180;

            Label lblPhone = new Label();
            lblPhone.Text = "Phone";
            lblPhone.Location = new Point(590, 80);
            lblPhone.AutoSize = true;

            txtPhone.Location = new Point(650, 78);
            txtPhone.Width = 180;

            Label lblDate = new Label();
            lblDate.Text = "Hire Date";
            lblDate.Location = new Point(20, 130);
            lblDate.AutoSize = true;

            dateHire.Location = new Point(120, 128);
            dateHire.Width = 180;
            dateHire.Format = DateTimePickerFormat.Short;

            Label lblSearch = new Label();
            lblSearch.Text = "Search";
            lblSearch.Location = new Point(330, 130);
            lblSearch.AutoSize = true;

            txtSearch.Location = new Point(380, 128);
            txtSearch.Width = 250;
            txtSearch.TextChanged += (s, e) => LoadStaff();

            // Buttons
            btnAdd.Text = "Add";
            btnAdd.Location = new Point(20, 185);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Text = "Update";
            btnUpdate.Location = new Point(120, 185);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(220, 185);
            btnDelete.Click += btnDelete_Click;

            btnClear.Text = "Clear";
            btnClear.Location = new Point(320, 185);
            btnClear.Click += btnClear_Click;

            Button[] buttons =
            {
                btnAdd,
                btnUpdate,
                btnDelete,
                btnClear
            };

            foreach (Button btn in buttons)
            {
                btn.Size = new Size(80, 35);
                btn.TextAlign = ContentAlignment.MiddleCenter;
                btn.Padding = new Padding(0);
                btn.Margin = new Padding(0);
                btn.Font = new Font("Arial", 9, FontStyle.Bold);

                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                btn.UseVisualStyleBackColor = false;
                btn.BackColor = primaryColor;
                btn.ForeColor = Color.White;

                btn.Cursor = Cursors.Hand;
            }

            // Data Grid
            grid.Location = new Point(20, 240);
            grid.Size = new Size(890, 340);

            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                darkPurple;

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 10, FontStyle.Bold);

            grid.ColumnHeadersHeight = 40;

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 215, 235);

            grid.DefaultCellStyle.SelectionForeColor =
                darkPurple;

            grid.RowTemplate.Height = 35;

            grid.CellClick += grid_CellClick;

            // Add Controls
            Controls.Add(lblTitle);

            Controls.Add(lblName);
            Controls.Add(txtName);

            Controls.Add(lblRole);
            Controls.Add(txtRole);

            Controls.Add(lblPhone);
            Controls.Add(txtPhone);

            Controls.Add(lblDate);
            Controls.Add(dateHire);

            Controls.Add(lblSearch);
            Controls.Add(txtSearch);

            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);

            Controls.Add(grid);
        }

        private void LoadStaff()
        {
            try
            {
                using var con =
                    new SqlConnection(Db.ConnectionString);

                con.Open();

                string query = @"
                    SELECT StaffID, FullName, Role, Phone, HireDate
                    FROM Staff
                    WHERE FullName LIKE @Search
                    OR Role LIKE @Search
                    OR Phone LIKE @Search
                    ORDER BY StaffID";

                using var cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Search", "%" + txtSearch.Text + "%"
                );

                DataTable dt = new DataTable();

                using var adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);

                grid.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load staff.\n" + ex.Message
                );
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Enter employee name.");
                return;
            }

            try
            {
                using var con =
                    new SqlConnection(Db.ConnectionString);

                con.Open();

                string query = @"
                    INSERT INTO Staff
                    (FullName, Role, Phone, HireDate)
                    VALUES
                    (@Name, @Role, @Phone, @HireDate)";

                using var cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Name", txtName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Role", txtRole.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Phone", txtPhone.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@HireDate", dateHire.Value.Date);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Employee added successfully.");

                ClearFields();
                LoadStaff();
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
                MessageBox.Show("Select an employee first.");
                return;
            }

            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Enter employee name.");
                return;
            }

            int id = Convert.ToInt32(
                grid.CurrentRow.Cells["StaffID"].Value);

            try
            {
                using var con =
                    new SqlConnection(Db.ConnectionString);

                con.Open();

                string query = @"
                    UPDATE Staff
                    SET FullName = @Name,
                        Role = @Role,
                        Phone = @Phone,
                        HireDate = @HireDate
                    WHERE StaffID = @ID";

                using var cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Name", txtName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Role", txtRole.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Phone", txtPhone.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@HireDate", dateHire.Value.Date);

                cmd.Parameters.AddWithValue("@ID", id);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Employee updated successfully.");

                ClearFields();
                LoadStaff();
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
                MessageBox.Show("Select an employee first.");
                return;
            }

            int id = Convert.ToInt32(
                grid.CurrentRow.Cells["StaffID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this employee?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using var con =
                    new SqlConnection(Db.ConnectionString);

                con.Open();

                string query = @"
                    DELETE FROM Staff
                    WHERE StaffID = @ID";

                using var cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ID", id);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Employee deleted successfully.");

                ClearFields();
                LoadStaff();
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Cannot delete this employee because the employee "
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
                row.Cells["FullName"].Value?.ToString() ?? "";

            txtRole.Text =
                row.Cells["Role"].Value?.ToString() ?? "";

            txtPhone.Text =
                row.Cells["Phone"].Value?.ToString() ?? "";

            if (row.Cells["HireDate"].Value != DBNull.Value)
            {
                dateHire.Value =
                    Convert.ToDateTime(row.Cells["HireDate"].Value);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtRole.Clear();
            txtPhone.Clear();

            dateHire.Value = DateTime.Today;

            grid.ClearSelection();
        }
    }
}