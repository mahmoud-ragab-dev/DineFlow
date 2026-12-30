using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace DineFlow
{
    public class AppSettings
    {
        public string RestaurantName { get; set; } = "DineFlow Restaurant";
        public string ThemeColor { get; set; } = "#55417A";

        private static string SettingsPath =>
            Path.Combine(Application.StartupPath, "settings.json");

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    string json = File.ReadAllText(SettingsPath);

                    return JsonSerializer.Deserialize<AppSettings>(json)
                           ?? new AppSettings();
                }
            }
            catch
            {
                return new AppSettings();
            }

            return new AppSettings();
        }

        public void Save()
        {
            string json = JsonSerializer.Serialize(
                this,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(SettingsPath, json);
        }
    }

    public partial class SettingsForm : Form
    {
        private TextBox txtRestaurantName = new TextBox();
        private ComboBox cmbTheme = new ComboBox();

        private Button btnSave = new Button();
        private Button btnDefault = new Button();

        private AppSettings settings;

        private readonly Color primaryColor =
            Color.FromArgb(85, 65, 122);

        private readonly Color darkPurple =
            Color.FromArgb(53, 43, 73);

        private readonly Color background =
            Color.FromArgb(242, 244, 246);

        private readonly Color darkGray =
            Color.FromArgb(69, 75, 80);

        public SettingsForm()
        {
            InitializeComponent();

            settings = AppSettings.Load();

            BuildForm();
            LoadSettings();
        }

        private void BuildForm()
        {
            Text = "DineFlow - Settings";
            Size = new Size(850, 600);
            MinimumSize = new Size(750, 500);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = background;
            Font = new Font("Segoe UI", 10);

            Label title = new Label()
            {
                Text = "System Settings",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = darkPurple,
                Location = new Point(35, 30),
                AutoSize = true
            };

            Label subtitle = new Label()
            {
                Text = "Manage your restaurant information and application appearance.",
                Font = new Font("Segoe UI", 10),
                ForeColor = darkGray,
                Location = new Point(38, 75),
                AutoSize = true
            };

            Panel settingsCard = new Panel()
            {
                Location = new Point(35, 125),
                Size = new Size(740, 340),
                BackColor = Color.White
            };

            Label sectionTitle = new Label()
            {
                Text = "General Preferences",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = darkPurple,
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label lblName = new Label()
            {
                Text = "Restaurant Name",
                Location = new Point(30, 85),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = darkPurple
            };

            txtRestaurantName.Location = new Point(30, 115);
            txtRestaurantName.Size = new Size(650, 35);
            txtRestaurantName.Font = new Font("Segoe UI", 11);
            txtRestaurantName.BorderStyle = BorderStyle.FixedSingle;

            Label lblTheme = new Label()
            {
                Text = "Application Theme",
                Location = new Point(30, 180),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = darkPurple
            };

            cmbTheme.Location = new Point(30, 210);
            cmbTheme.Size = new Size(300, 35);
            cmbTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTheme.Font = new Font("Segoe UI", 10);
            cmbTheme.BackColor = Color.White;
            cmbTheme.ForeColor = darkGray;

            cmbTheme.Items.Add("Purple");
            cmbTheme.Items.Add("Dark Purple");
            cmbTheme.Items.Add("Gray");

            btnSave.Text = "Save Settings";
            btnSave.Location = new Point(30, 275);
            btnSave.Size = new Size(160, 42);
            StyleButton(btnSave, primaryColor);
            btnSave.Click += btnSave_Click;

            btnDefault.Text = "Restore Default";
            btnDefault.Location = new Point(210, 275);
            btnDefault.Size = new Size(160, 42);
            StyleButton(btnDefault, darkGray);
            btnDefault.Click += btnDefault_Click;

            settingsCard.Controls.Add(sectionTitle);
            settingsCard.Controls.Add(lblName);
            settingsCard.Controls.Add(txtRestaurantName);
            settingsCard.Controls.Add(lblTheme);
            settingsCard.Controls.Add(cmbTheme);
            settingsCard.Controls.Add(btnSave);
            settingsCard.Controls.Add(btnDefault);

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(settingsCard);
        }

        private void StyleButton(Button btn, Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Padding = new Padding(0);
            btn.Margin = new Padding(0);

            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        private void LoadSettings()
        {
            txtRestaurantName.Text = settings.RestaurantName;

            if (settings.ThemeColor == "#352B49")
                cmbTheme.SelectedItem = "Dark Purple";
            else if (settings.ThemeColor == "#454B50")
                cmbTheme.SelectedItem = "Gray";
            else
                cmbTheme.SelectedItem = "Purple";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRestaurantName.Text))
            {
                MessageBox.Show(
                    "Please enter restaurant name.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            settings.RestaurantName =
                txtRestaurantName.Text.Trim();

            if (cmbTheme.SelectedItem?.ToString() == "Dark Purple")
                settings.ThemeColor = "#352B49";
            else if (cmbTheme.SelectedItem?.ToString() == "Gray")
                settings.ThemeColor = "#454B50";
            else
                settings.ThemeColor = "#55417A";

            try
            {
                settings.Save();

                MessageBox.Show(
                    "Settings saved successfully!",
                    "DineFlow",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving settings:\n" + ex.Message,
                    "Settings Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDefault_Click(object sender, EventArgs e)
        {
            settings = new AppSettings();

            txtRestaurantName.Text = settings.RestaurantName;
            cmbTheme.SelectedItem = "Purple";

            MessageBox.Show(
                "Default values restored. Click Save Settings to apply them.",
                "DineFlow",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}