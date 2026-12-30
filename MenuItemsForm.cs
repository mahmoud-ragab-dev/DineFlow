using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DineFlow
{
    public class MenuItemCard : UserControl
    {
        public event EventHandler? EditClicked;
        public event EventHandler? DeleteClicked;

        private PictureBox picture;

        private readonly Color primaryColor =
            Color.FromArgb(85, 65, 122);

        private readonly Color darkPurple =
            Color.FromArgb(53, 43, 73);

        public MenuItemCard(
            string name,
            decimal price,
            bool available,
            Image? image)
        {
            Size = new Size(225, 275);
            Margin = new Padding(10);
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;

            picture = new PictureBox
            {
                Location = new Point(7, 7),
                Size = new Size(209, 145),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(242, 244, 246),
                Image = image
            };

            Label lblName = new Label
            {
                Text = name,
                Location = new Point(8, 158),
                Size = new Size(207, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = darkPurple
            };

            Label lblPrice = new Label
            {
                Text = price.ToString("N2") + " EGP",
                Location = new Point(8, 188),
                Size = new Size(207, 25),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = primaryColor
            };

            Label lblStatus = new Label
            {
                Text = available ? "Available" : "Unavailable",
                Location = new Point(8, 213),
                Size = new Size(207, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = available
                    ? Color.FromArgb(85, 65, 122)
                    : Color.DarkRed,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            Button btnEdit = MakeButton(
                "Edit", 8, primaryColor);

            Button btnDelete = MakeButton(
                "Delete", 116, Color.FromArgb(69, 75, 80));

            btnEdit.Click += (s, e) =>
                EditClicked?.Invoke(this, EventArgs.Empty);

            btnDelete.Click += (s, e) =>
                DeleteClicked?.Invoke(this, EventArgs.Empty);

            Controls.AddRange(new Control[]
            {
                picture,
                lblName,
                lblPrice,
                lblStatus,
                btnEdit,
                btnDelete
            });
        }

        private Button MakeButton(string text, int left, Color color)
        {
            return new Button
            {
                Text = text,
                Location = new Point(left, 239),
                Size = new Size(100, 30),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && picture != null)
            {
                picture.Image?.Dispose();
                picture.Image = null;
            }

            base.Dispose(disposing);
        }
    }

    public partial class MenuItemsForm : Form
    {
        // PURPLE THEME
        private readonly Color olive =
            Color.FromArgb(85, 65, 122);

        private readonly Color darkGreen =
            Color.FromArgb(53, 43, 73);

        private readonly Color background =
            Color.FromArgb(242, 244, 246);

        private readonly Color darkGray =
            Color.FromArgb(69, 75, 80);

        private readonly string imagesDir =
            Path.Combine(Application.StartupPath, "Images");

        private TextBox txtSearch = new TextBox();
        private TextBox txtName = new TextBox();

        private ComboBox cmbFilterCategory = new ComboBox();
        private ComboBox cmbFilterAvailable = new ComboBox();
        private ComboBox cmbCategory = new ComboBox();

        private NumericUpDown numMin = new NumericUpDown();
        private NumericUpDown numMax = new NumericUpDown();
        private NumericUpDown numPrice = new NumericUpDown();

        private CheckBox chkAvailable = new CheckBox();

        private PictureBox picImage = new PictureBox();

        private FlowLayoutPanel flpMenu = new FlowLayoutPanel();

        private int selectedId = 0;
        private bool ready = false;
        private string imageName = "";

        public MenuItemsForm()
        {
            InitializeComponent();

            Text = "DineFlow - Menu Management";
            BackColor = background;
            Font = new Font("Segoe UI", 10);
            MinimumSize = new Size(900, 600);
            ClientSize = new Size(1150, 700);
            StartPosition = FormStartPosition.CenterParent;

            CreateInterface();

            Load += MenuItemsForm_Load;
        }

        private void CreateInterface()
        {
            Label title = new Label
            {
                Text = "Menu Management",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = olive,
                Location = new Point(20, 10),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Manage restaurant food and drinks",
                ForeColor = Color.Gray,
                Location = new Point(25, 55),
                AutoSize = true
            };

            FlowLayoutPanel filters = new FlowLayoutPanel
            {
                Location = new Point(20, 90),
                Size = new Size(1080, 55),
                Anchor = AnchorStyles.Top | AnchorStyles.Left |
                         AnchorStyles.Right,
                WrapContents = false,
                AutoScroll = true,
                BackColor = background,
                Padding = new Padding(3)
            };

            filters.Controls.AddRange(new Control[]
            {
                MakeLabel("Search:"), txtSearch,
                MakeLabel("Category:"), cmbFilterCategory,
                MakeLabel("Status:"), cmbFilterAvailable,
                MakeLabel("Min Price:"), numMin,
                MakeLabel("Max Price:"), numMax
            });

            txtSearch.Width = 130;

            cmbFilterCategory.Width = 130;
            cmbFilterCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbFilterAvailable.Width = 110;
            cmbFilterAvailable.DropDownStyle =
                ComboBoxStyle.DropDownList;

            numMin.Width = 75;
            numMin.Maximum = 100000;
            numMin.DecimalPlaces = 2;

            numMax.Width = 75;
            numMax.Maximum = 100000;
            numMax.Value = 100000;
            numMax.DecimalPlaces = 2;

            Panel content = new Panel
            {
                Location = new Point(20, 150),
                Size = new Size(1080, 480),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                BackColor = background
            };

            Panel editor = new Panel
            {
                Dock = DockStyle.Right,
                Width = 280,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            Label editorTitle = new Label
            {
                Text = "Add / Edit Item",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = olive,
                Location = new Point(12, 10),
                AutoSize = true
            };

            Label nameLabel = MakeLabel("Item Name");
            nameLabel.Location = new Point(12, 55);

            txtName.Location = new Point(12, 80);
            txtName.Size = new Size(240, 28);
            txtName.MaxLength = 100;

            Label categoryLabel = MakeLabel("Category");
            categoryLabel.Location = new Point(12, 120);

            cmbCategory.Location = new Point(12, 145);
            cmbCategory.Size = new Size(240, 28);
            cmbCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;

            Label priceLabel = MakeLabel("Price (EGP)");
            priceLabel.Location = new Point(12, 185);

            numPrice.Location = new Point(12, 210);
            numPrice.Size = new Size(240, 28);
            numPrice.Maximum = 100000;
            numPrice.DecimalPlaces = 2;

            chkAvailable.Text = "Available";
            chkAvailable.Location = new Point(12, 250);
            chkAvailable.Checked = true;
            chkAvailable.AutoSize = true;
            chkAvailable.ForeColor = darkGreen;

            Label imageLabel = MakeLabel("Food Image");
            imageLabel.Location = new Point(12, 280);

            picImage.Location = new Point(12, 305);
            picImage.Size = new Size(240, 110);
            picImage.SizeMode = PictureBoxSizeMode.Zoom;
            picImage.BackColor = background;
            picImage.BorderStyle = BorderStyle.FixedSingle;

            Button btnBrowse = MakeButton("Choose Image", darkGray);
            btnBrowse.Location = new Point(12, 425);
            btnBrowse.Size = new Size(240, 34);
            btnBrowse.Click += (s, e) => BrowseImage();

            Button btnAdd = MakeButton("Add Item", olive);
            btnAdd.Location = new Point(12, 470);
            btnAdd.Size = new Size(112, 36);
            btnAdd.Click += (s, e) => Add();

            Button btnUpdate = MakeButton("Update", darkGray);
            btnUpdate.Location = new Point(140, 470);
            btnUpdate.Size = new Size(112, 36);
            btnUpdate.Click += (s, e) => UpdateItem();

            Button btnDelete = MakeButton("Delete Selected", Color.FromArgb(69, 75, 80));
            btnDelete.Location = new Point(12, 515);
            btnDelete.Size = new Size(112, 36);
            btnDelete.Click += (s, e) => Delete();

            Button btnClear = MakeButton("Clear", darkGray);
            btnClear.Location = new Point(140, 515);
            btnClear.Size = new Size(112, 36);
            btnClear.Click += (s, e) => ClearInputs();

            editor.Controls.AddRange(new Control[]
            {
                editorTitle,
                nameLabel,
                txtName,
                categoryLabel,
                cmbCategory,
                priceLabel,
                numPrice,
                chkAvailable,
                imageLabel,
                picImage,
                btnBrowse,
                btnAdd,
                btnUpdate,
                btnDelete,
                btnClear
            });

            flpMenu.Dock = DockStyle.Fill;
            flpMenu.AutoScroll = true;
            flpMenu.WrapContents = true;
            flpMenu.BackColor = background;
            flpMenu.Padding = new Padding(5);

            content.Controls.Add(flpMenu);
            content.Controls.Add(editor);

            Controls.Add(content);
            Controls.Add(filters);
            Controls.Add(subtitle);
            Controls.Add(title);
        }

        private Label MakeLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                ForeColor = darkGreen,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Margin = new Padding(5, 8, 2, 0)
            };
        }

        private Button MakeButton(string text, Color color)
        {
            return new Button
            {
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
        }

        private DataTable GetTable(
            string query,
            params SqlParameter[] parameters)
        {
            using SqlConnection con =
                new SqlConnection(Db.ConnectionString);

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddRange(parameters);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);

            DataTable table = new DataTable();
            adapter.Fill(table);

            return table;
        }

        private void MenuItemsForm_Load(object? sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(imagesDir);

                cmbFilterAvailable.Items.AddRange(
                    new object[]
                    {
                        "All",
                        "Available",
                        "Unavailable"
                    });

                cmbFilterAvailable.SelectedIndex = 0;

                FillCombo(cmbFilterCategory, true);
                FillCombo(cmbCategory, false);

                ready = true;

                txtSearch.TextChanged += (s, a) => LoadItems();

                cmbFilterCategory.SelectedIndexChanged +=
                    (s, a) => LoadItems();

                cmbFilterAvailable.SelectedIndexChanged +=
                    (s, a) => LoadItems();

                numMin.ValueChanged += (s, a) => LoadItems();
                numMax.ValueChanged += (s, a) => LoadItems();

                LoadItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading menu:\n" + ex.Message);
            }
        }

        private void FillCombo(ComboBox combo, bool includeAll)
        {
            string query;

            if (includeAll)
            {
                query = @"
                    SELECT 0 AS CategoryID, 'All' AS Name
                    UNION ALL
                    SELECT CategoryID, Name
                    FROM Categories
                    ORDER BY CategoryID";
            }
            else
            {
                query = @"
                    SELECT CategoryID, Name
                    FROM Categories
                    ORDER BY Name";
            }

            combo.DisplayMember = "Name";
            combo.ValueMember = "CategoryID";
            combo.DataSource = GetTable(query);
        }

        private void LoadItems()
        {
            if (!ready ||
                cmbFilterCategory.SelectedValue == null ||
                cmbFilterAvailable.SelectedIndex < 0)
                return;

            if (numMin.Value > numMax.Value)
                return;

            try
            {
                DataTable table = GetTable(
                    @"
                    SELECT
                        m.MenuItemID,
                        m.Name,
                        m.CategoryID,
                        c.Name AS Category,
                        m.Price,
                        m.IsAvailable,
                        m.ImagePath
                    FROM MenuItems m
                    INNER JOIN Categories c
                        ON c.CategoryID = m.CategoryID
                    WHERE m.Name LIKE @search
                    AND (@category = 0 OR m.CategoryID = @category)
                    AND (
                        @status = 0
                        OR (@status = 1 AND m.IsAvailable = 1)
                        OR (@status = 2 AND m.IsAvailable = 0)
                    )
                    AND m.Price BETWEEN @min AND @max
                    ORDER BY m.Name",

                    new SqlParameter(
                        "@search",
                        "%" + txtSearch.Text.Trim() + "%"),

                    new SqlParameter(
                        "@category",
                        Convert.ToInt32(cmbFilterCategory.SelectedValue)),

                    new SqlParameter(
                        "@status",
                        cmbFilterAvailable.SelectedIndex),

                    new SqlParameter("@min", numMin.Value),
                    new SqlParameter("@max", numMax.Value)
                );

                while (flpMenu.Controls.Count > 0)
                {
                    Control oldCard = flpMenu.Controls[0];
                    flpMenu.Controls.RemoveAt(0);
                    oldCard.Dispose();
                }

                foreach (DataRow row in table.Rows)
                {
                    DataRow currentRow = row;

                    Image? itemImage =
                        LoadImage(row["ImagePath"] as string);

                    MenuItemCard card = new MenuItemCard(
                        Convert.ToString(row["Name"]) ?? "",
                        Convert.ToDecimal(row["Price"]),
                        Convert.ToBoolean(row["IsAvailable"]),
                        itemImage
                    );

                    card.EditClicked += (s, e) =>
                        FillFields(currentRow);

                    card.DeleteClicked += (s, e) =>
                        DeleteItem(
                            Convert.ToInt32(currentRow["MenuItemID"]));

                    flpMenu.Controls.Add(card);
                }

                if (table.Rows.Count == 0)
                {
                    Label emptyLabel = new Label
                    {
                        Text = "No menu items found.",
                        AutoSize = true,
                        Font = new Font("Segoe UI", 13, FontStyle.Bold),
                        ForeColor = darkGreen,
                        Margin = new Padding(20)
                    };

                    flpMenu.Controls.Add(emptyLabel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading items:\n" + ex.Message);
            }
        }

        private Image? LoadImage(string? file)
        {
            if (string.IsNullOrWhiteSpace(file))
                return null;

            string path = Path.Combine(imagesDir, file);

            if (!File.Exists(path))
                return null;

            try
            {
                using Image original = Image.FromFile(path);
                return new Bitmap(original);
            }
            catch
            {
                return null;
            }
        }

        private void BrowseImage()
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Choose Food Image",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                Directory.CreateDirectory(imagesDir);

                string extension =
                    Path.GetExtension(dialog.FileName);

                string newName =
                    Guid.NewGuid().ToString() + extension;

                string destination =
                    Path.Combine(imagesDir, newName);

                File.Copy(dialog.FileName, destination);

                imageName = newName;

                picImage.Image?.Dispose();
                picImage.Image = LoadImage(imageName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load image:\n" + ex.Message);
            }
        }

        private void FillFields(DataRow row)
        {
            selectedId =
                Convert.ToInt32(row["MenuItemID"]);

            txtName.Text =
                Convert.ToString(row["Name"]) ?? "";

            cmbCategory.SelectedValue =
                Convert.ToInt32(row["CategoryID"]);

            numPrice.Value = Math.Min(
                numPrice.Maximum,
                Math.Max(
                    numPrice.Minimum,
                    Convert.ToDecimal(row["Price"])
                )
            );

            chkAvailable.Checked =
                Convert.ToBoolean(row["IsAvailable"]);

            imageName =
                row["ImagePath"] == DBNull.Value
                    ? ""
                    : Convert.ToString(row["ImagePath"]) ?? "";

            picImage.Image?.Dispose();
            picImage.Image = LoadImage(imageName);
        }

        private bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the item name.");
                txtName.Focus();
                return false;
            }

            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Please choose a category.");
                return false;
            }

            if (numPrice.Value <= 0)
            {
                MessageBox.Show("Price must be greater than zero.");
                return false;
            }

            return true;
        }

        private void Add()
        {
            if (!IsValid())
                return;

            string query = @"
                INSERT INTO MenuItems
                (Name, CategoryID, Price, IsAvailable, ImagePath)
                VALUES
                (@name, @category, @price, @available, @image)";

            RunItemCommand(query, "Item added successfully!");
        }

        private void UpdateItem()
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select an item first.");
                return;
            }

            if (!IsValid())
                return;

            string query = @"
                UPDATE MenuItems
                SET
                    Name = @name,
                    CategoryID = @category,
                    Price = @price,
                    IsAvailable = @available,
                    ImagePath = @image
                WHERE MenuItemID = @id";

            RunItemCommand(query, "Item updated successfully!");
        }

        private void RunItemCommand(
            string query,
            string successMessage)
        {
            try
            {
                using SqlConnection con =
                    new SqlConnection(Db.ConnectionString);

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.Add(
                    "@name", System.Data.SqlDbType.NVarChar, 100
                ).Value = txtName.Text.Trim();

                cmd.Parameters.Add(
                    "@category", System.Data.SqlDbType.Int
                ).Value = cmbCategory.SelectedValue!;

                cmd.Parameters.Add(
                    "@price", System.Data.SqlDbType.Decimal
                ).Value = numPrice.Value;

                cmd.Parameters["@price"].Precision = 18;
                cmd.Parameters["@price"].Scale = 2;

                cmd.Parameters.Add(
                    "@available", System.Data.SqlDbType.Bit
                ).Value = chkAvailable.Checked;

                cmd.Parameters.Add(
                    "@image", System.Data.SqlDbType.NVarChar, 500
                ).Value = string.IsNullOrWhiteSpace(imageName)
                    ? DBNull.Value
                    : imageName;

                if (selectedId != 0)
                {
                    cmd.Parameters.Add(
                        "@id", System.Data.SqlDbType.Int
                    ).Value = selectedId;
                }

                con.Open();

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show(successMessage);
                    ClearInputs();
                    LoadItems();
                }
                else
                {
                    MessageBox.Show("No item was changed.");
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "This item is used in old orders. " +
                    "Mark it as unavailable instead.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error:\n" + ex.Message);
            }
        }

        private void Delete()
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select an item first.");
                return;
            }

            DeleteItem(selectedId);
        }

        private void DeleteItem(int id)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this item?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using SqlConnection con =
                    new SqlConnection(Db.ConnectionString);

                using SqlCommand cmd = new SqlCommand(
                    "DELETE FROM MenuItems WHERE MenuItemID = @id",
                    con);

                cmd.Parameters.Add(
                    "@id", System.Data.SqlDbType.Int
                ).Value = id;

                con.Open();

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Item deleted successfully!");
                    ClearInputs();
                    LoadItems();
                }
                else
                {
                    MessageBox.Show("Item was not found.");
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "This item is used in old orders. " +
                    "Mark it as unavailable instead.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting item:\n" + ex.Message);
            }
        }

        private void ClearInputs()
        {
            selectedId = 0;
            imageName = "";

            txtName.Clear();
            numPrice.Value = 0;
            chkAvailable.Checked = true;

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;

            picImage.Image?.Dispose();
            picImage.Image = null;
        }
    }
}