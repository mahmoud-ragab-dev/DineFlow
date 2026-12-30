using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DineFlow
{
    public class ReservationsForm : Form
    {
        private DataGridView grid = new DataGridView();

        private ComboBox cmbCustomer = new ComboBox();
        private ComboBox cmbTable = new ComboBox();
        private ComboBox cmbStatus = new ComboBox();

        private DateTimePicker dtpDate = new DateTimePicker();
        private DateTimePicker dtpTime = new DateTimePicker();

        private TextBox txtGuests = new TextBox();
        private TextBox txtSearch = new TextBox();

        private Button btnAdd = new Button();
        private Button btnUpdate = new Button();
        private Button btnDelete = new Button();
        private Button btnClear = new Button();

        private int selectedReservationID = 0;

        private const int ReservationDuration = 90;

        private readonly Color primaryColor =
            Color.FromArgb(85, 65, 122);

        private readonly Color darkPurple =
            Color.FromArgb(53, 43, 73);

        private readonly Color background =
            Color.FromArgb(242, 244, 246);

        private readonly Color darkGray =
            Color.FromArgb(69, 75, 80);

        public ReservationsForm()
        {
            BuildForm();

            LoadCustomers();
            LoadTables();
            LoadReservations();
        }

        private void BuildForm()
        {
            Text = "Reservations Management";
            BackColor = background;
            Font = new Font("Segoe UI", 10);
            MinimumSize = new Size(850, 600);

            Label title = new Label
            {
                Text = "Reservations Management",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = darkPurple,
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Manage customer bookings and table schedules",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(30, 68),
                AutoSize = true
            };

            // Customer
            AddLabel("Customer", 30, 120);

            cmbCustomer.Location = new Point(150, 117);
            cmbCustomer.Size = new Size(200, 30);
            cmbCustomer.DropDownStyle =
                ComboBoxStyle.DropDownList;
            StyleComboBox(cmbCustomer);

            // Table
            AddLabel("Table", 30, 170);

            cmbTable.Location = new Point(150, 167);
            cmbTable.Size = new Size(200, 30);
            cmbTable.DropDownStyle =
                ComboBoxStyle.DropDownList;
            StyleComboBox(cmbTable);

            // Date
            AddLabel("Date", 30, 220);

            dtpDate.Location = new Point(150, 217);
            dtpDate.Size = new Size(200, 30);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.MinDate = DateTime.Today;

            // Time
            AddLabel("Time", 400, 120);

            dtpTime.Location = new Point(550, 117);
            dtpTime.Size = new Size(180, 30);
            dtpTime.Format = DateTimePickerFormat.Time;
            dtpTime.ShowUpDown = true;

            // Guests
            AddLabel("Guests", 400, 170);

            txtGuests.Location = new Point(550, 167);
            txtGuests.Size = new Size(180, 30);
            StyleTextBox(txtGuests);

            // Status
            AddLabel("Status", 400, 220);

            cmbStatus.Location = new Point(550, 217);
            cmbStatus.Size = new Size(180, 30);
            cmbStatus.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbStatus.Items.AddRange(new object[]
            {
                "Pending",
                "Confirmed",
                "Cancelled",
                "Completed"
            });

            cmbStatus.SelectedIndex = 0;
            StyleComboBox(cmbStatus);

            // Buttons
            StyleButton(btnAdd, "Add", primaryColor);
            btnAdd.Location = new Point(770, 117);
            btnAdd.Click += btnAdd_Click;

            StyleButton(btnUpdate, "Update", darkPurple);
            btnUpdate.Location = new Point(770, 167);
            btnUpdate.Click += btnUpdate_Click;

            StyleButton(
                btnDelete,
                "Delete",
                Color.FromArgb(170, 65, 65));

            btnDelete.Location = new Point(770, 217);
            btnDelete.Click += btnDelete_Click;

            StyleButton(btnClear, "Clear", darkGray);
            btnClear.Location = new Point(770, 267);
            btnClear.Click += btnClear_Click;

            // Search
            AddLabel("Search", 30, 290);

            txtSearch.Location = new Point(150, 287);
            txtSearch.Size = new Size(280, 30);
            StyleTextBox(txtSearch);

            txtSearch.TextChanged += (s, e) =>
                LoadReservations(txtSearch.Text);

            // Grid
            grid.Location = new Point(30, 340);
            grid.Size = new Size(960, 270);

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

            grid.RowTemplate.Height = 36;
            grid.ColumnHeadersHeight = 40;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                darkPurple;

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            grid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = darkGray;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(247, 246, 250);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(225, 218, 238);

            grid.DefaultCellStyle.SelectionForeColor =
                darkPurple;

            grid.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.CellClick += grid_CellClick;

            // Add all controls to the form
            Controls.Add(title);
            Controls.Add(subtitle);

            Controls.Add(cmbCustomer);
            Controls.Add(cmbTable);
            Controls.Add(cmbStatus);

            Controls.Add(dtpDate);
            Controls.Add(dtpTime);

            Controls.Add(txtGuests);
            Controls.Add(txtSearch);

            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);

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

        private void LoadCustomers()
        {
            using SqlConnection con =
                new SqlConnection(Db.ConnectionString);

            string query =
                "SELECT CustomerID, Name FROM Customers ORDER BY Name";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            cmbCustomer.DataSource = dt;
            cmbCustomer.DisplayMember = "Name";
            cmbCustomer.ValueMember = "CustomerID";
        }

        private void LoadTables()
        {
            using SqlConnection con =
                new SqlConnection(Db.ConnectionString);

            string query = @"
                SELECT TableID, TableNumber, Capacity
                FROM Tables
                ORDER BY TableNumber";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            cmbTable.DataSource = dt;
            cmbTable.DisplayMember = "TableNumber";
            cmbTable.ValueMember = "TableID";
        }

        private void LoadReservations(string search = "")
        {
            try
            {
                using SqlConnection con =
                    new SqlConnection(Db.ConnectionString);

                string query = @"
                    SELECT
                        r.ReservationID,
                        r.CustomerID,
                        r.TableID,
                        c.Name AS Customer,
                        t.TableNumber,
                        r.ReservationDate,
                        r.ReservationTime,
                        r.NumberOfGuests,
                        r.Status
                    FROM Reservations r
                    INNER JOIN Customers c
                        ON r.CustomerID = c.CustomerID
                    INNER JOIN Tables t
                        ON r.TableID = t.TableID
                    WHERE c.Name LIKE @Search
                       OR CAST(t.TableNumber AS NVARCHAR(20)) LIKE @Search
                    ORDER BY r.ReservationDate, r.ReservationTime";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Search", "%" + search + "%");

                DataTable dt = new DataTable();

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                adapter.Fill(dt);

                grid.DataSource = dt;

                grid.Columns["ReservationID"].Visible = false;
                grid.Columns["CustomerID"].Visible = false;
                grid.Columns["TableID"].Visible = false;

                grid.Columns["ReservationDate"].DefaultCellStyle.Format =
                    "dd/MM/yyyy";

                grid.Columns["ReservationTime"].DefaultCellStyle.Format =
                    @"hh\:mm";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading reservations:\n" + ex.Message);
            }
        }

        private bool ValidateInputs()
        {
            if (cmbCustomer.SelectedValue == null ||
                cmbTable.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select a customer and a table.");
                return false;
            }

            if (!int.TryParse(txtGuests.Text, out int guests) ||
                guests <= 0)
            {
                MessageBox.Show(
                    "Enter a valid number of guests.");
                return false;
            }

            if (!(cmbTable.SelectedItem is DataRowView selectedTable))
            {
                MessageBox.Show(
                    "Please select a valid table.");
                return false;
            }

            int capacity =
                Convert.ToInt32(selectedTable["Capacity"]);

            if (guests > capacity)
            {
                MessageBox.Show(
                    "Number of guests is greater than table capacity.");
                return false;
            }

            if (dtpDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show(
                    "Reservation date cannot be in the past.");
                return false;
            }

            return true;
        }

        private bool HasConflict(
            SqlConnection con,
            int tableID,
            DateTime reservationDate,
            TimeSpan reservationTime,
            int excludeReservationID = 0)
        {
            DateTime newStart =
                reservationDate.Date.Add(reservationTime);

            DateTime newEnd =
                newStart.AddMinutes(ReservationDuration);

            string query = @"
                SELECT ReservationDate, ReservationTime
                FROM Reservations
                WHERE TableID = @TableID
                  AND ReservationDate >= @StartDate
                  AND ReservationDate <= @EndDate
                  AND Status IN ('Pending', 'Confirmed')
                  AND ReservationID <> @ExcludeID";

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@TableID", tableID);

            cmd.Parameters.AddWithValue(
                "@StartDate",
                reservationDate.Date.AddDays(-1));

            cmd.Parameters.AddWithValue(
                "@EndDate",
                reservationDate.Date.AddDays(1));

            cmd.Parameters.AddWithValue(
                "@ExcludeID", excludeReservationID);

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                DateTime existingDate =
                    Convert.ToDateTime(reader["ReservationDate"]);

                TimeSpan existingTime =
                    (TimeSpan)reader["ReservationTime"];

                DateTime existingStart =
                    existingDate.Date.Add(existingTime);

                DateTime existingEnd =
                    existingStart.AddMinutes(ReservationDuration);

                bool overlap =
                    existingStart < newEnd &&
                    existingEnd > newStart;

                if (overlap)
                    return true;
            }

            return false;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                using SqlConnection con =
                    new SqlConnection(Db.ConnectionString);

                con.Open();

                int tableID =
                    Convert.ToInt32(cmbTable.SelectedValue);

                if (cmbStatus.Text != "Cancelled" &&
                    cmbStatus.Text != "Completed" &&
                    HasConflict(
                        con,
                        tableID,
                        dtpDate.Value.Date,
                        dtpTime.Value.TimeOfDay))
                {
                    MessageBox.Show(
                        "This table already has a reservation at this time. Choose another time.");

                    return;
                }

                string query = @"
                    INSERT INTO Reservations
                    (CustomerID, TableID, ReservationDate,
                     ReservationTime, NumberOfGuests, Status)
                    VALUES
                    (@CustomerID, @TableID, @Date,
                     @Time, @Guests, @Status)";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@CustomerID", cmbCustomer.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@TableID", tableID);

                cmd.Parameters.AddWithValue(
                    "@Date", dtpDate.Value.Date);

                cmd.Parameters.AddWithValue(
                    "@Time", dtpTime.Value.TimeOfDay);

                cmd.Parameters.AddWithValue(
                    "@Guests", int.Parse(txtGuests.Text));

                cmd.Parameters.AddWithValue(
                    "@Status", cmbStatus.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Reservation added successfully.");

                ClearFields();
                LoadReservations(txtSearch.Text);
                LoadTables();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error adding reservation:\n" + ex.Message);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedReservationID == 0)
            {
                MessageBox.Show(
                    "Select a reservation first.");
                return;
            }

            if (!ValidateInputs())
                return;

            try
            {
                using SqlConnection con =
                    new SqlConnection(Db.ConnectionString);

                con.Open();

                int tableID =
                    Convert.ToInt32(cmbTable.SelectedValue);

                if (cmbStatus.Text != "Cancelled" &&
                    cmbStatus.Text != "Completed" &&
                    HasConflict(
                        con,
                        tableID,
                        dtpDate.Value.Date,
                        dtpTime.Value.TimeOfDay,
                        selectedReservationID))
                {
                    MessageBox.Show(
                        "This table already has another reservation at this time.");

                    return;
                }

                string query = @"
                    UPDATE Reservations
                    SET CustomerID = @CustomerID,
                        TableID = @TableID,
                        ReservationDate = @Date,
                        ReservationTime = @Time,
                        NumberOfGuests = @Guests,
                        Status = @Status
                    WHERE ReservationID = @ID";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@CustomerID", cmbCustomer.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@TableID", tableID);

                cmd.Parameters.AddWithValue(
                    "@Date", dtpDate.Value.Date);

                cmd.Parameters.AddWithValue(
                    "@Time", dtpTime.Value.TimeOfDay);

                cmd.Parameters.AddWithValue(
                    "@Guests", int.Parse(txtGuests.Text));

                cmd.Parameters.AddWithValue(
                    "@Status", cmbStatus.Text);

                cmd.Parameters.AddWithValue(
                    "@ID", selectedReservationID);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Reservation updated successfully.");

                ClearFields();
                LoadReservations(txtSearch.Text);
                LoadTables();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating reservation:\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedReservationID == 0)
            {
                MessageBox.Show(
                    "Select a reservation first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this reservation?",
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
                    "DELETE FROM Reservations WHERE ReservationID = @ID";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ID", selectedReservationID);

                con.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Reservation deleted successfully.");

                ClearFields();
                LoadReservations(txtSearch.Text);
                LoadTables();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting reservation:\n" + ex.Message);
            }
        }

        private void grid_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            selectedReservationID =
                Convert.ToInt32(
                    row.Cells["ReservationID"].Value);

            cmbCustomer.SelectedValue =
                Convert.ToInt32(
                    row.Cells["CustomerID"].Value);

            cmbTable.SelectedValue =
                Convert.ToInt32(
                    row.Cells["TableID"].Value);

            DateTime selectedDate =
                Convert.ToDateTime(
                    row.Cells["ReservationDate"].Value);

            dtpDate.Value = selectedDate;

            TimeSpan selectedTime =
                (TimeSpan)row.Cells["ReservationTime"].Value;

            dtpTime.Value =
                DateTime.Today.Add(selectedTime);

            txtGuests.Text =
                row.Cells["NumberOfGuests"].Value.ToString();

            cmbStatus.Text =
                row.Cells["Status"].Value.ToString();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedReservationID = 0;

            txtGuests.Clear();

            cmbStatus.SelectedIndex = 0;

            if (cmbCustomer.Items.Count > 0)
                cmbCustomer.SelectedIndex = 0;

            if (cmbTable.Items.Count > 0)
                cmbTable.SelectedIndex = 0;

            dtpDate.Value = DateTime.Today;
            dtpTime.Value = DateTime.Now;

            grid.ClearSelection();
        }
    }
}