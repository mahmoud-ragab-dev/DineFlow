using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DineFlow
{
    public class TablesForm : Form
    {
        private DataGridView grid = new DataGridView();

        private TextBox txtNumber = new TextBox();
        private TextBox txtCapacity = new TextBox();
        private TextBox txtSearch = new TextBox();

        private ComboBox cmbStatus = new ComboBox();

        private Button btnAdd = new Button();
        private Button btnUpdate = new Button();
        private Button btnDelete = new Button();
        private Button btnClear = new Button();

        private int selectedTableID = 0;

        private readonly Color primaryColor =
            Color.FromArgb(85, 65, 122);

        private readonly Color darkPurple =
            Color.FromArgb(53, 43, 73);

        private readonly Color background =
            Color.FromArgb(242, 244, 246);

        private readonly Color darkGray =
            Color.FromArgb(69, 75, 80);

        public TablesForm()
        {
            BuildForm();
            LoadTables();
        }

        private void BuildForm()
        {
            Text = "Tables Management";
            BackColor = background;
            Font = new Font("Segoe UI", 10);
            MinimumSize = new Size(750, 550);

            Label title = new Label
            {
                Text = "Tables Management",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = darkPurple,
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Manage restaurant tables and availability",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(30, 68),
                AutoSize = true
            };

            // Table Number
            AddLabel("Table Number", 30, 120);

            txtNumber.Location = new Point(150, 117);
            txtNumber.Size = new Size(190, 30);
            StyleTextBox(txtNumber);

            // Capacity
            AddLabel("Capacity", 380, 120);

            txtCapacity.Location = new Point(465, 117);
            txtCapacity.Size = new Size(150, 30);
            StyleTextBox(txtCapacity);

            // Status
            AddLabel("Status", 30, 175);

            cmbStatus.Location = new Point(150, 172);
            cmbStatus.Size = new Size(190, 30);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbStatus.Items.AddRange(new object[]
            {
                "Available",
                "Occupied",
                "Reserved"
            });

            cmbStatus.SelectedIndex = 0;
            StyleComboBox(cmbStatus);

            // Buttons
            StyleButton(btnAdd, "Add", primaryColor);
            btnAdd.Location = new Point(380, 170);
            btnAdd.Click += btnAdd_Click;

            StyleButton(btnUpdate, "Update", darkPurple);
            btnUpdate.Location = new Point(485, 170);
            btnUpdate.Click += btnUpdate_Click;

            StyleButton(
                btnDelete,
                "Delete",
                Color.FromArgb(170, 65, 65));

            btnDelete.Location = new Point(590, 170);
            btnDelete.Click += btnDelete_Click;

            StyleButton(btnClear, "Clear", darkGray);
            btnClear.Location = new Point(695, 170);
            btnClear.Click += btnClear_Click;

            // Search
            AddLabel("Search Tables", 30, 240);

            txtSearch.Location = new Point(150, 237);
            txtSearch.Size = new Size(280, 30);
            StyleTextBox(txtSearch);

            txtSearch.TextChanged += (s, e) =>
                LoadTables(txtSearch.Text);

            // DataGridView
            grid.Location = new Point(30, 290);
            grid.Size = new Size(820, 240);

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

            // Add ALL controls to the form
            Controls.Add(title);
            Controls.Add(subtitle);

            Controls.Add(txtNumber);
            Controls.Add(txtCapacity);
            Controls.Add(cmbStatus);

            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);

            Controls.Add(txtSearch);
            Controls.Add(grid);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = darkPurple,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            Controls.Add(lbl);
        }

        private void StyleTextBox(TextBox txt)
        {
            txt.Font = new Font("Segoe UI", 10);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Color.White;
            txt.ForeColor = darkGray;
        }

        private void StyleComboBox(ComboBox cmb)
        {
            cmb.Font = new Font("Segoe UI", 10);
            cmb.BackColor = Color.White;
            cmb.ForeColor = darkGray;
        }

        private void StyleButton(
            Button btn,
            string text,
            Color color)
        {
            btn.Text = text;
            btn.Size = new Size(95, 36);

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

        private void LoadTables(string search = "")
        {
            try
            {
                using SqlConnection con =
                    new SqlConnection(Db.ConnectionString);

                string query = @"
                    SELECT TableID, TableNumber, Capacity, Status
                    FROM Tables
                    WHERE CAST(TableNumber AS NVARCHAR(20)) LIKE @Search
                    ORDER BY TableNumber";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Search", "%" + search + "%");

                DataTable dt = new DataTable();

                con.Open();

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                adapter.Fill(dt);

                grid.DataSource = dt;

                if (grid.Columns["TableID"] != null)
                    grid.Columns["TableID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading tables:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs()
        {
            if (!int.TryParse(txtNumber.Text, out int number) ||
                !int.TryParse(txtCapacity.Text, out int capacity) ||
                number <= 0 || capacity <= 0)
            {
                MessageBox.Show(
                    "Enter a valid table number and capacity.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (cmbStatus.SelectedIndex < 0)
            {
                MessageBox.Show("Select a table status.");
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                using SqlConnection con =
                    new SqlConnection(Db.ConnectionString);

                string query = @"
                    INSERT INTO Tables (TableNumber, Capacity, Status)
                    VALUES (@Number, @Capacity, @Status)";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Number", int.Parse(txtNumber.Text));

                cmd.Parameters.AddWithValue(
                    "@Capacity", int.Parse(txtCapacity.Text));

                cmd.Parameters.AddWithValue(
                    "@Status", cmbStatus.Text);

                con.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Table added successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
                LoadTables(txtSearch.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error adding table:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedTableID == 0)
            {
                MessageBox.Show("Select a table first.");
                return;
            }

            if (!ValidateInputs())
                return;

            try
            {
                using SqlConnection con =
                    new SqlConnection(Db.ConnectionString);

                string query = @"
                    UPDATE Tables
                    SET TableNumber = @Number,
                        Capacity = @Capacity,
                        Status = @Status
                    WHERE TableID = @ID";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Number", int.Parse(txtNumber.Text));

                cmd.Parameters.AddWithValue(
                    "@Capacity", int.Parse(txtCapacity.Text));

                cmd.Parameters.AddWithValue(
                    "@Status", cmbStatus.Text);

                cmd.Parameters.AddWithValue(
                    "@ID", selectedTableID);

                con.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Table updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
                LoadTables(txtSearch.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating table:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedTableID == 0)
            {
                MessageBox.Show("Select a table first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this table?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using SqlConnection con =
                    new SqlConnection(Db.ConnectionString);

                string query =
                    "DELETE FROM Tables WHERE TableID = @ID";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ID", selectedTableID);

                con.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Table deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
                LoadTables(txtSearch.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not delete this table.\n"
                    + "It may be linked to an existing reservation.\n\n"
                    + ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void grid_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            selectedTableID =
                Convert.ToInt32(row.Cells["TableID"].Value);

            txtNumber.Text =
                row.Cells["TableNumber"].Value.ToString();

            txtCapacity.Text =
                row.Cells["Capacity"].Value.ToString();

            cmbStatus.Text =
                row.Cells["Status"].Value.ToString();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedTableID = 0;

            txtNumber.Clear();
            txtCapacity.Clear();

            cmbStatus.SelectedIndex = 0;

            grid.ClearSelection();
        }
    }
}