using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DineFlow
{
    public partial class OrdersForm : Form
    {
        // Editor tab
        private readonly ComboBox cmbCustomer = new ComboBox();
        private readonly ComboBox cmbStaff = new ComboBox();
        private readonly ComboBox cmbOrderType = new ComboBox();
        private readonly ComboBox cmbMenuItem = new ComboBox();
        private readonly DateTimePicker dtpOrderDate = new DateTimePicker();
        private readonly NumericUpDown numQuantity = new NumericUpDown();
        private readonly DataGridView grid = new DataGridView();
        private readonly Button btnSave = new Button();
        private readonly Label lblTotal = new Label();

        // List tab
        private readonly TextBox txtSearch = new TextBox();
        private readonly ComboBox cmbFilterType = new ComboBox();
        private readonly CheckBox chkDate = new CheckBox();
        private readonly DateTimePicker dtpFrom = new DateTimePicker();
        private readonly DateTimePicker dtpTo = new DateTimePicker();
        private readonly DataGridView gridOrders = new DataGridView();

        private readonly TabControl tabs = new TabControl();
        private readonly TabPage pageEditor = new TabPage("New Order");
        private readonly TabPage pageList = new TabPage("Orders List");

        private readonly DataTable orderItems = new DataTable();

        private int? editingOrderId = null;
        private bool resettingFilters = false;

        // PURPLE THEME
        private readonly Color olive = Color.FromArgb(85, 65, 122);
        private readonly Color darkGreen = Color.FromArgb(53, 43, 73);
        private readonly Color background = Color.FromArgb(242, 244, 246);
        private readonly Color darkGray = Color.FromArgb(69, 75, 80);
        private readonly Color hoverPurple = Color.FromArgb(105, 85, 145);
        private readonly Color selectedPurple = Color.FromArgb(225, 218, 238);

        public OrdersForm()
        {
            CreateOrderItemsTable();
            BuildForm();

            try
            {
                LoadCombo(cmbCustomer,
                    "SELECT CustomerID, Name FROM Customers ORDER BY Name",
                    "Name", "CustomerID");

                LoadCombo(cmbStaff,
                    "SELECT StaffID, FullName FROM Staff ORDER BY FullName",
                    "FullName", "StaffID");

                LoadCombo(cmbMenuItem,
                    @"SELECT MenuItemID, Name, Price FROM MenuItems
                      WHERE IsAvailable = 1 ORDER BY Name",
                    "Name", "MenuItemID");
            }
            catch (SqlException)
            {
                ShowError("Could not load data. Check the database connection.");
            }

            LoadOrders();
        }

        // =========================
        // FORM DESIGN
        // =========================

        private void BuildForm()
        {
            Text = "Orders Management";
            BackColor = background;
            Font = new Font("Segoe UI", 10);
            MinimumSize = new Size(750, 550);
            ClientSize = new Size(950, 650);

            Label title = new Label();
            title.Text = "Orders Management";
            title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            title.ForeColor = olive;
            title.Dock = DockStyle.Top;
            title.Height = 60;
            title.Padding = new Padding(15, 8, 0, 0);

            tabs.Dock = DockStyle.Fill;
            tabs.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            pageEditor.BackColor = background;
            pageList.BackColor = background;

            tabs.TabPages.Add(pageEditor);
            tabs.TabPages.Add(pageList);

            BuildEditorTab();
            BuildListTab();

            Controls.Add(tabs);
            Controls.Add(title);
        }

        // =========================
        // NEW ORDER TAB
        // =========================

        private void BuildEditorTab()
        {
            FlowLayoutPanel top = CreatePanel(DockStyle.Top);

            SetupCombo(cmbCustomer, 190);
            SetupCombo(cmbStaff, 190);
            SetupCombo(cmbOrderType, 130);

            cmbOrderType.Items.AddRange(
                new object[] { "Dine In", "Takeaway", "Delivery" });

            cmbOrderType.SelectedIndex = 0;

            SetupDatePicker(dtpOrderDate, "dd/MM/yyyy HH:mm", 170);

            AddField(top, "Customer", cmbCustomer);
            AddField(top, "Staff", cmbStaff);
            AddField(top, "Order Type", cmbOrderType);
            AddField(top, "Order Date", dtpOrderDate);

            top.SetFlowBreak(dtpOrderDate, true);

            SetupCombo(cmbMenuItem, 250);

            numQuantity.Minimum = 1;
            numQuantity.Maximum = 100;
            numQuantity.Width = 70;

            AddField(top, "Menu Item", cmbMenuItem);
            AddField(top, "Quantity", numQuantity);

            top.Controls.Add(
                CreateButton("Add Item", olive, btnAddItem_Click));

            top.Controls.Add(
                CreateButton("Remove Item", darkGray, btnRemoveItem_Click));

            SetupGrid(grid);

            AddColumn(grid, "Item Name", "Item Name", "");
            AddColumn(grid, "Quantity", "Quantity", "");
            AddColumn(grid, "Unit Price", "Unit Price", "N2");
            AddColumn(grid, "Subtotal", "Subtotal", "N2");

            grid.DataSource = orderItems;

            FlowLayoutPanel bottom = CreatePanel(DockStyle.Bottom);

            lblTotal.Text = "Total: 0.00 EGP";
            lblTotal.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTotal.ForeColor = darkGreen;
            lblTotal.AutoSize = true;
            lblTotal.Margin = new Padding(3, 5, 40, 3);

            StyleButton(btnSave, "Save Order", olive);
            btnSave.Click += btnSave_Click;

            bottom.Controls.Add(lblTotal);
            bottom.Controls.Add(btnSave);

            bottom.Controls.Add(
                CreateButton("Clear", darkGray,
                (s, e) => ClearOrder()));

            pageEditor.Controls.Add(grid);
            pageEditor.Controls.Add(top);
            pageEditor.Controls.Add(bottom);
        }

        // =========================
        // ORDERS LIST TAB
        // =========================

        private void BuildListTab()
        {
            FlowLayoutPanel top = CreatePanel(DockStyle.Top);

            txtSearch.Width = 180;
            txtSearch.TextChanged += FilterChanged;

            SetupCombo(cmbFilterType, 130);

            cmbFilterType.Items.AddRange(
                new object[] { "All", "Dine In", "Takeaway", "Delivery" });

            cmbFilterType.SelectedIndex = 0;
            cmbFilterType.SelectedIndexChanged += FilterChanged;

            chkDate.Text = "Filter by date";
            chkDate.AutoSize = true;
            chkDate.Margin = new Padding(10, 5, 3, 3);
            chkDate.CheckedChanged += FilterChanged;

            SetupDatePicker(dtpFrom, "dd/MM/yyyy", 120);
            SetupDatePicker(dtpTo, "dd/MM/yyyy", 120);

            dtpFrom.Value = DateTime.Today.AddMonths(-1);

            dtpFrom.ValueChanged += FilterChanged;
            dtpTo.ValueChanged += FilterChanged;

            AddField(top, "Customer Name", txtSearch);
            AddField(top, "Type", cmbFilterType);

            top.SetFlowBreak(cmbFilterType, true);

            top.Controls.Add(chkDate);

            AddField(top, "From", dtpFrom);
            AddField(top, "To", dtpTo);

            top.Controls.Add(
                CreateButton("Reset", darkGray, btnReset_Click));

            SetupGrid(gridOrders);

            AddColumn(gridOrders, "OrderID", "Order ID", "");
            AddColumn(gridOrders, "Customer", "Customer", "");
            AddColumn(gridOrders, "Staff", "Staff", "");
            AddColumn(gridOrders, "OrderType", "Order Type", "");
            AddColumn(gridOrders, "OrderDate", "Order Date", "dd/MM/yyyy HH:mm");
            AddColumn(gridOrders, "Total", "Total", "N2");

            FlowLayoutPanel bottom = CreatePanel(DockStyle.Bottom);

            bottom.Controls.Add(
                CreateButton("Edit", olive, btnEdit_Click));

            bottom.Controls.Add(
                CreateButton("Delete", Color.Firebrick, btnDelete_Click));

            pageList.Controls.Add(gridOrders);
            pageList.Controls.Add(top);
            pageList.Controls.Add(bottom);
        }

        // =========================
        // COMMON CONTROLS
        // =========================

        private FlowLayoutPanel CreatePanel(DockStyle dock)
        {
            return new FlowLayoutPanel
            {
                Dock = dock,
                AutoSize = true,
                Padding = new Padding(10),
                BackColor = background
            };
        }

        private void AddField(
            FlowLayoutPanel panel,
            string text,
            Control control)
        {
            panel.Controls.Add(new Label
            {
                Text = text,
                AutoSize = true,
                ForeColor = darkGreen,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(10, 6, 3, 3)
            });

            panel.Controls.Add(control);
        }

        private void SetupCombo(ComboBox combo, int width)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Width = width;
            combo.Font = new Font("Segoe UI", 10);
        }

        private void SetupDatePicker(
            DateTimePicker picker,
            string format,
            int width)
        {
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = format;
            picker.Width = width;
        }

        private Button CreateButton(
            string text,
            Color color,
            EventHandler onClick)
        {
            Button btn = new Button();

            StyleButton(btn, text, color);
            btn.Click += onClick;

            return btn;
        }

        private void StyleButton(
            Button btn,
            string text,
            Color color)
        {
            btn.Text = text;
            btn.Size = new Size(120, 34);

            btn.BackColor = color;
            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.FlatAppearance.MouseOverBackColor = hoverPurple;
            btn.FlatAppearance.MouseDownBackColor = darkGreen;

            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        private void SetupGrid(DataGridView g)
        {
            g.Dock = DockStyle.Fill;
            g.AutoGenerateColumns = false;
            g.ReadOnly = true;

            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;

            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;

            g.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.RowHeadersVisible = false;

            g.EnableHeadersVisualStyles = false;

            // PURPLE HEADER
            g.ColumnHeadersDefaultCellStyle.BackColor = olive;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = olive;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            g.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = darkGreen;

            g.DefaultCellStyle.SelectionBackColor = selectedPurple;
            g.DefaultCellStyle.SelectionForeColor = darkGreen;

            g.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            g.GridColor = Color.FromArgb(230, 230, 235);
            g.RowTemplate.Height = 32;
            g.ColumnHeadersHeight = 40;
        }

        private void AddColumn(
            DataGridView g,
            string property,
            string header,
            string format)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = property,
                DataPropertyName = property,
                HeaderText = header
            };

            column.DefaultCellStyle.Format = format;
            g.Columns.Add(column);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(
                message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // =========================
        // DATA LOADING
        // =========================

        private void CreateOrderItemsTable()
        {
            orderItems.Columns.Add("MenuItemID", typeof(int));
            orderItems.Columns.Add("Item Name", typeof(string));
            orderItems.Columns.Add("Quantity", typeof(int));
            orderItems.Columns.Add("Unit Price", typeof(decimal));
            orderItems.Columns.Add("Subtotal", typeof(decimal));
        }

        private void LoadCombo(
            ComboBox combo,
            string query,
            string display,
            string value)
        {
            using var con = new SqlConnection(Db.ConnectionString);
            using var adapter = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            combo.DisplayMember = display;
            combo.ValueMember = value;
            combo.DataSource = dt;
        }

        private void LoadOrders()
        {
            if (chkDate.Checked &&
                dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show(
                    "The 'From' date must be before the 'To' date.");

                return;
            }

            string query = @"
                SELECT o.OrderID,
                       ISNULL(c.Name, 'Walk-in') AS Customer,
                       s.FullName AS Staff,
                       o.OrderType,
                       o.OrderDate,
                       o.Total
                FROM Orders o
                LEFT JOIN Customers c
                    ON c.CustomerID = o.CustomerID
                LEFT JOIN Staff s
                    ON s.StaffID = o.StaffID
                WHERE ISNULL(c.Name, 'Walk-in')
                    LIKE '%' + @Search + '%'
                  AND (@Type = 'All' OR o.OrderType = @Type)
                  AND (@UseDate = 0 OR
                      (o.OrderDate >= @From AND o.OrderDate < @To))
                ORDER BY o.OrderDate DESC";

            try
            {
                using var con = new SqlConnection(Db.ConnectionString);
                using var cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Search", txtSearch.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Type", cmbFilterType.Text);

                cmd.Parameters.AddWithValue(
                    "@UseDate", chkDate.Checked);

                cmd.Parameters.AddWithValue(
                    "@From", dtpFrom.Value.Date);

                cmd.Parameters.AddWithValue(
                    "@To", dtpTo.Value.Date.AddDays(1));

                using var adapter = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                gridOrders.DataSource = dt;
            }
            catch (SqlException)
            {
                ShowError(
                    "Could not load orders. Check the database connection.");
            }
        }

        private void FilterChanged(object? sender, EventArgs e)
        {
            if (!resettingFilters)
                LoadOrders();
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            resettingFilters = true;

            txtSearch.Clear();
            cmbFilterType.SelectedIndex = 0;
            chkDate.Checked = false;

            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;

            resettingFilters = false;

            LoadOrders();
        }

        // =========================
        // ORDER ITEMS
        // =========================

        private void btnAddItem_Click(object? sender, EventArgs e)
        {
            if (cmbMenuItem.SelectedItem is not DataRowView item)
            {
                MessageBox.Show("Select a menu item.");
                return;
            }

            int id = Convert.ToInt32(item["MenuItemID"]);
            int quantity = Convert.ToInt32(numQuantity.Value);

            foreach (DataRow row in orderItems.Rows)
            {
                if (Convert.ToInt32(row["MenuItemID"]) == id)
                {
                    int newQuantity =
                        Convert.ToInt32(row["Quantity"]) + quantity;

                    row["Quantity"] = newQuantity;

                    row["Subtotal"] =
                        newQuantity * Convert.ToDecimal(row["Unit Price"]);

                    UpdateTotal();
                    return;
                }
            }

            decimal price = Convert.ToDecimal(item["Price"]);

            orderItems.Rows.Add(
                id,
                item["Name"].ToString(),
                quantity,
                price,
                quantity * price);

            UpdateTotal();
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (grid.CurrentRow?.DataBoundItem is not DataRowView view)
            {
                MessageBox.Show("Select an item to remove.");
                return;
            }

            orderItems.Rows.Remove(view.Row);
            UpdateTotal();
        }

        private decimal CalculateTotal()
        {
            decimal total = 0;

            foreach (DataRow row in orderItems.Rows)
            {
                total += Convert.ToDecimal(row["Subtotal"]);
            }

            return total;
        }

        private void UpdateTotal()
        {
            lblTotal.Text =
                "Total: " + CalculateTotal().ToString("N2") + " EGP";
        }

        // =========================
        // SAVE ORDER
        // =========================

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (cmbStaff.SelectedValue == null)
            {
                MessageBox.Show("Select a staff member.");
                return;
            }

            if (cmbOrderType.SelectedIndex < 0)
            {
                MessageBox.Show("Select an order type.");
                return;
            }

            if (orderItems.Rows.Count == 0)
            {
                MessageBox.Show("Add at least one item.");
                return;
            }

            try
            {
                using var con = new SqlConnection(Db.ConnectionString);
                con.Open();

                using var transaction = con.BeginTransaction();

                string orderQuery = editingOrderId == null
                    ? @"INSERT INTO Orders
                        (CustomerID, StaffID, OrderType, OrderDate, Total)
                        OUTPUT INSERTED.OrderID
                        VALUES
                        (@CustomerID, @StaffID, @OrderType, @OrderDate, @Total)"

                    : @"UPDATE Orders
                        SET CustomerID = @CustomerID,
                            StaffID = @StaffID,
                            OrderType = @OrderType,
                            OrderDate = @OrderDate,
                            Total = @Total
                        OUTPUT INSERTED.OrderID
                        WHERE OrderID = @OrderID";

                int orderId;

                using (var cmd = new SqlCommand(
                    orderQuery, con, transaction))
                {
                    cmd.Parameters.AddWithValue(
                        "@CustomerID",
                        cmbCustomer.SelectedValue ?? DBNull.Value);

                    cmd.Parameters.AddWithValue(
                        "@StaffID", cmbStaff.SelectedValue);

                    cmd.Parameters.AddWithValue(
                        "@OrderType", cmbOrderType.Text);

                    cmd.Parameters.AddWithValue(
                        "@OrderDate", dtpOrderDate.Value);

                    cmd.Parameters.AddWithValue(
                        "@Total", CalculateTotal());

                    if (editingOrderId != null)
                    {
                        cmd.Parameters.AddWithValue(
                            "@OrderID", editingOrderId.Value);
                    }

                    object? result = cmd.ExecuteScalar();

                    if (result == null)
                    {
                        ShowError("This order no longer exists.");
                        return;
                    }

                    orderId = Convert.ToInt32(result);
                }

                if (editingOrderId != null)
                {
                    using var cmd = new SqlCommand(
                        "DELETE FROM OrderItems WHERE OrderID = @OrderID",
                        con, transaction);

                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    cmd.ExecuteNonQuery();
                }

                foreach (DataRow row in orderItems.Rows)
                {
                    using var cmd = new SqlCommand(
                        @"INSERT INTO OrderItems
                          (OrderID, MenuItemID, Quantity, UnitPrice)
                          VALUES
                          (@OrderID, @MenuItemID, @Quantity, @UnitPrice)",
                        con, transaction);

                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    cmd.Parameters.AddWithValue(
                        "@MenuItemID", row["MenuItemID"]);

                    cmd.Parameters.AddWithValue(
                        "@Quantity", row["Quantity"]);

                    cmd.Parameters.AddWithValue(
                        "@UnitPrice", row["Unit Price"]);

                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();

                MessageBox.Show(
                    "Order saved successfully.\nOrder ID: " + orderId,
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearOrder();
                LoadOrders();
            }
            catch (SqlException)
            {
                ShowError(
                    "Could not save the order. Check the database connection and try again.");
            }
        }

        // =========================
        // EDIT ORDER
        // =========================

        private int? SelectedOrderId()
        {
            if (gridOrders.CurrentRow?.DataBoundItem is DataRowView view)
            {
                return Convert.ToInt32(view["OrderID"]);
            }

            MessageBox.Show("Select an order first.");
            return null;
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            int? id = SelectedOrderId();

            if (id == null)
                return;

            if (editingOrderId == null &&
                orderItems.Rows.Count > 0 &&
                MessageBox.Show(
                    "Discard the unsaved order?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using var con = new SqlConnection(Db.ConnectionString);

                DataTable order = new DataTable();

                using (var adapter = new SqlDataAdapter(
                    "SELECT * FROM Orders WHERE OrderID = @OrderID", con))
                {
                    adapter.SelectCommand!.Parameters.AddWithValue(
                        "@OrderID", id.Value);

                    adapter.Fill(order);
                }

                if (order.Rows.Count == 0)
                {
                    ShowError("This order no longer exists.");
                    LoadOrders();
                    return;
                }

                DataTable items = new DataTable();

                using (var adapter = new SqlDataAdapter(
                    @"SELECT i.MenuItemID, m.Name,
                             i.Quantity, i.UnitPrice
                      FROM OrderItems i
                      JOIN MenuItems m
                          ON m.MenuItemID = i.MenuItemID
                      WHERE i.OrderID = @OrderID", con))
                {
                    adapter.SelectCommand!.Parameters.AddWithValue(
                        "@OrderID", id.Value);

                    adapter.Fill(items);
                }

                DataRow o = order.Rows[0];

                SelectValue(cmbCustomer, o["CustomerID"]);
                SelectValue(cmbStaff, o["StaffID"]);

                cmbOrderType.SelectedItem = o["OrderType"].ToString();

                dtpOrderDate.Value =
                    Convert.ToDateTime(o["OrderDate"]);

                orderItems.Clear();

                foreach (DataRow row in items.Rows)
                {
                    int quantity = Convert.ToInt32(row["Quantity"]);
                    decimal price = Convert.ToDecimal(row["UnitPrice"]);

                    orderItems.Rows.Add(
                        row["MenuItemID"],
                        row["Name"],
                        quantity,
                        price,
                        quantity * price);
                }

                UpdateTotal();

                editingOrderId = id;

                pageEditor.Text = "Edit Order #" + id;
                btnSave.Text = "Update Order";

                tabs.SelectedTab = pageEditor;
            }
            catch (SqlException)
            {
                ShowError(
                    "Could not open the order. Check the database connection.");
            }
        }

        private void SelectValue(ComboBox combo, object value)
        {
            if (value == DBNull.Value)
            {
                combo.SelectedIndex = -1;
            }
            else
            {
                combo.SelectedValue = value;
            }
        }

        // =========================
        // DELETE ORDER
        // =========================

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            int? id = SelectedOrderId();

            if (id == null)
                return;

            if (MessageBox.Show(
                "Delete order #" + id + "?",
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using var con = new SqlConnection(Db.ConnectionString);
                con.Open();

                using var transaction = con.BeginTransaction();

                using (var cmd = new SqlCommand(
                    @"DELETE FROM OrderItems WHERE OrderID = @OrderID;
                      DELETE FROM Orders WHERE OrderID = @OrderID;",
                    con, transaction))
                {
                    cmd.Parameters.AddWithValue("@OrderID", id.Value);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();

                if (editingOrderId == id)
                    ClearOrder();

                MessageBox.Show("Order deleted.");

                LoadOrders();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ShowError(
                    "This order is used by other records, so it cannot be deleted.");
            }
            catch (SqlException)
            {
                ShowError(
                    "Could not delete the order. Check the database connection.");
            }
        }

        // =========================
        // CLEAR ORDER
        // =========================

        private void ClearOrder()
        {
            editingOrderId = null;

            pageEditor.Text = "New Order";
            btnSave.Text = "Save Order";

            orderItems.Clear();
            UpdateTotal();

            cmbOrderType.SelectedIndex = 0;

            dtpOrderDate.Value = DateTime.Now;
            numQuantity.Value = 1;

            if (cmbCustomer.Items.Count > 0)
                cmbCustomer.SelectedIndex = 0;

            if (cmbStaff.Items.Count > 0)
                cmbStaff.SelectedIndex = 0;

            if (cmbMenuItem.Items.Count > 0)
                cmbMenuItem.SelectedIndex = 0;
        }
    }
}