
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using ParkingGarage.Control;

namespace ParkingGarage.Boundary
{
    public sealed class StartupForm : Form
    {
        private readonly StartupControl control;
        private readonly bool demo;

        internal Button CustomerButton { get; }
        internal Button EmployeeButton { get; }
        internal Label StatusLabel { get; }
        internal bool Ready { get; private set; }

        public StartupForm(
            StartupControl control,
            bool demo = false,
            bool initializeOnShow = true)
        {
            this.control = control ??
                throw new ArgumentNullException(nameof(control));

            this.demo = demo;

            // Window settings
            Text = "On-yeka Parking Spot | STARTUP FIX";
            StartPosition = FormStartPosition.CenterScreen;

            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 10);

            ClientSize = new Size(760, 690);
            MinimumSize = new Size(700, 650);

            BackColor = Color.FromArgb(247, 249, 251);
            ForeColor = Color.FromArgb(18, 42, 72);

            // Main layout
            TableLayoutPanel page = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9,
                Padding = new Padding(30, 22, 30, 20),
                Margin = Padding.Empty,
                BackColor = BackColor
            };

            page.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            // Give each element a dedicated area
            page.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 72));

            page.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 36));

            page.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 200));

            page.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 58));

            page.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 78));

            page.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45));

            page.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            page.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 52));

            page.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32));

            Controls.Add(page);

            // Application title
            Label heading = new Label
            {
                Text = "On-yeka Parking Spot",
                Font = new Font(
                    "Segoe UI", 20, FontStyle.Bold),

                Dock = DockStyle.Fill,
                AutoSize = false,

                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(18, 42, 72),
                Margin = Padding.Empty
            };

            page.Controls.Add(heading, 0, 0);

            // Welcome text
            Label intro = new Label
            {
                Text = "Welcome to On-yeka Parking Spot.",
                Font = new Font("Segoe UI", 11),
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(80, 105, 130),
                Margin = Padding.Empty
            };

            page.Controls.Add(intro, 0, 1);

            // Parking garage image
            GarageArt garageArt = new GarageArt
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 8, 0, 8)
            };

            page.Controls.Add(garageArt, 0, 2);

            // Role selection title
            Label selectionHeading = new Label
            {
                Text = "Choose how you want to sign in",
                Font = new Font(
                    "Segoe UI", 15, FontStyle.Bold),

                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(18, 42, 72),
                Margin = Padding.Empty
            };

            page.Controls.Add(selectionHeading, 0, 3);

            // Customer / Employee buttons
            TableLayoutPanel choices = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty
            };

            choices.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            choices.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            choices.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            CustomerButton = new Button
            {
                Text = "Customer",
                AccessibleName = "Customer",
                Dock = DockStyle.Fill,
                Font = new Font(
                    "Segoe UI", 13, FontStyle.Bold),
                BackColor = Color.FromArgb(39, 108, 88),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 4, 9, 4),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            CustomerButton.FlatAppearance.BorderSize = 0;

            EmployeeButton = new Button
            {
                Text = "Employee",
                AccessibleName = "Employee",
                Dock = DockStyle.Fill,
                Font = new Font(
                    "Segoe UI", 13, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(18, 42, 72),
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(9, 4, 0, 4),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            EmployeeButton.FlatAppearance.BorderColor =
                Color.FromArgb(190, 200, 210);

            CustomerButton.Enabled = false;
            EmployeeButton.Enabled = false;

            CustomerButton.Click += (_, _) =>
                OpenRole("Customer");

            EmployeeButton.Click += (_, _) =>
                OpenRole("Employee");

            choices.Controls.Add(CustomerButton, 0, 0);
            choices.Controls.Add(EmployeeButton, 1, 0);

            page.Controls.Add(choices, 0, 4);

            // Database initialization status
            StatusLabel = new Label
            {
                Text = "Preparing the local database...",
                Font = new Font("Segoe UI", 10),
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(80, 105, 130),
                Margin = Padding.Empty
            };

            page.Controls.Add(StatusLabel, 0, 5);

            // Close button container
            FlowLayoutPanel closePanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            // Explicit size and font prevent oversized Close text
            Button exit = new Button
            {
                Text = "Close",
                Width = 110,
                Height = 38,
                Font = new Font(
                    "Segoe UI", 10, FontStyle.Regular),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(18, 42, 72),
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 4, 0, 0),
                AutoSize = false,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            exit.FlatAppearance.BorderColor =
                Color.FromArgb(190, 200, 210);

            exit.Click += (_, _) => Close();

            closePanel.Controls.Add(exit);
            page.Controls.Add(closePanel, 0, 7);

            CancelButton = exit;

            // Footer
            Label footer = new Label
            {
                Text = demo
                    ? "Startup preview | Database and login connect during team integration"
                    : "Desktop application | Local garage records",

                Font = new Font("Segoe UI", 9),
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(100, 120, 140),
                Margin = Padding.Empty
            };

            page.Controls.Add(footer, 0, 8);

            // Initialize database when the form appears
            if (initializeOnShow)
            {
                Shown += async (_, _) =>
                    await InitializeAsync();
            }
        }

        // Initialize database and enable login buttons
        internal async Task InitializeAsync()
        {
            try
            {
                await Task.Run(() =>
                {
                    control.startup();
                });

                Ready = true;

                CustomerButton.Enabled = true;
                EmployeeButton.Enabled = true;

                StatusLabel.Text = demo
                    ? "Preview ready - database and login are not connected"
                    : "Ready to sign in";

                StatusLabel.ForeColor =
                    Color.FromArgb(39, 108, 88);

                CustomerButton.Focus();
            }
            catch (Exception)
            {
                Ready = false;

                CustomerButton.Enabled = false;
                EmployeeButton.Enabled = false;

                StatusLabel.Text =
                    "Could not prepare the database. " +
                    "Close and try again, or contact your team.";

                StatusLabel.ForeColor = Color.Firebrick;
            }
        }

        // Open Customer or Employee login
        private void OpenRole(string role)
        {
            if (!Ready)
                return;

            Hide();

            try
            {
                control.OpenLogin(this, role);
            }
            finally
            {
                Show();
                Activate();
            }
        }
    }
}
