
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

            // Window configuration
            Text = "On-yeka Parking Spot";
            StartPosition = FormStartPosition.CenterScreen;

            // Use consistent pixel-based sizing.
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font(
                "Segoe UI", 16,
                FontStyle.Regular,
                GraphicsUnit.Pixel);

            ClientSize = new Size(760, 720);
            MinimumSize = new Size(690, 650);

            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            ShowInTaskbar = true;

            BackColor = Color.FromArgb(247, 249, 251);
            ForeColor = Color.FromArgb(18, 42, 72);

            // Main viewport
            Panel viewport = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = BackColor
            };

            Controls.Add(viewport);

            // Fixed-width content prevents stretching
            // when the window is maximized.
            TableLayoutPanel page = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 8,
                Width = 620,
                Height = 638,
                Dock = DockStyle.None,
                AutoSize = false,
                Padding = new Padding(0, 16, 0, 16),
                Margin = Padding.Empty,
                BackColor = BackColor
            };

            page.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            int[] rowHeights =
            {
                78,  // Main heading
                40,  // Welcome message
                204, // Garage image
                62,  // Sign-in heading
                76,  // Role buttons
                48,  // Status
                58,  // Close button
                36   // Footer
            };

            foreach (int height in rowHeights)
            {
                page.RowStyles.Add(
                    new RowStyle(
                        SizeType.Absolute, height));
            }

            viewport.Controls.Add(page);

            // Main heading
            Label heading = new Label
            {
                Text = "On-yeka Parking Spot",
                Font = new Font(
                    "Segoe UI", 32,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),

                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = false,
                UseCompatibleTextRendering = false,

                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 3, 0, 7),
                Margin = Padding.Empty,

                ForeColor = Color.FromArgb(18, 42, 72)
            };

            page.Controls.Add(heading, 0, 0);

            // Welcome message
            Label intro = new Label
            {
                Text = "Welcome to On-yeka Parking Spot.",
                Font = new Font(
                    "Segoe UI", 18,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = Padding.Empty,

                ForeColor = Color.FromArgb(80, 105, 130)
            };

            page.Controls.Add(intro, 0, 1);

            // Parking garage image
            GarageArt garageArt = new GarageArt
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 8, 0, 10)
            };

            page.Controls.Add(garageArt, 0, 2);

            // Sign-in section heading
            Label selectionHeading = new Label
            {
                Text = "Choose how you want to sign in",

                Font = new Font(
                    "Segoe UI", 23,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),

                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = false,
                UseCompatibleTextRendering = false,

                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 4, 0, 7),
                Margin = Padding.Empty,

                ForeColor = Color.FromArgb(18, 42, 72)
            };

            page.Controls.Add(selectionHeading, 0, 3);

            // Customer and employee button layout
            TableLayoutPanel choices = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            choices.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            choices.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            choices.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            // Customer button
            CustomerButton = new Button
            {
                Text = "Customer",
                AccessibleName = "Customer",
                Dock = DockStyle.Fill,

                AutoSize = false,
                AutoEllipsis = false,
                TextAlign = ContentAlignment.MiddleCenter,

                Font = new Font(
                    "Segoe UI", 20,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),

                BackColor = Color.FromArgb(39, 108, 88),
                ForeColor = Color.White,

                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 5, 8, 5),
                Padding = Padding.Empty,

                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            CustomerButton.FlatAppearance.BorderSize = 0;

            // Employee button
            EmployeeButton = new Button
            {
                Text = "Employee",
                AccessibleName = "Employee",
                Dock = DockStyle.Fill,

                AutoSize = false,
                AutoEllipsis = false,
                TextAlign = ContentAlignment.MiddleCenter,

                Font = new Font(
                    "Segoe UI", 20,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),

                BackColor = Color.White,
                ForeColor = Color.FromArgb(18, 42, 72),

                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(8, 5, 0, 5),
                Padding = Padding.Empty,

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

            // Database status
            StatusLabel = new Label
            {
                Text = "Preparing the local database...",

                Font = new Font(
                    "Segoe UI", 18,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,

                Margin = Padding.Empty,
                ForeColor = Color.FromArgb(80, 105, 130)
            };

            page.Controls.Add(StatusLabel, 0, 5);

            // Close button layout
            TableLayoutPanel closePanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = new Padding(0, 5, 0, 5)
            };

            closePanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            closePanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 126));

            closePanel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            Button exit = new Button
            {
                Text = "Close",
                AccessibleName = "Close application",

                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = false,
                TextAlign = ContentAlignment.MiddleCenter,

                Font = new Font(
                    "Segoe UI", 17,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                BackColor = Color.White,
                ForeColor = Color.FromArgb(18, 42, 72),

                FlatStyle = FlatStyle.Flat,
                Margin = Padding.Empty,
                Padding = Padding.Empty,

                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            exit.FlatAppearance.BorderColor =
                Color.FromArgb(190, 200, 210);

            exit.Click += (_, _) => Close();

            closePanel.Controls.Add(exit, 1, 0);
            page.Controls.Add(closePanel, 0, 6);

            CancelButton = exit;

            // Footer
            Label footer = new Label
            {
                Text = demo
                    ? "Startup preview | Database and login connect during team integration"
                    : "",

                Font = new Font(
                    "Segoe UI", 14,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,

                ForeColor = Color.FromArgb(100, 120, 140),
                Margin = Padding.Empty
            };

            page.Controls.Add(footer, 0, 7);

            // Center the fixed-width content.
            void CenterContent()
            {
                int left = Math.Max(
                    12,
                    (viewport.ClientSize.Width - page.Width) / 2);

                page.Location = new Point(left, 12);
            }

            viewport.Resize += (_, _) =>
                CenterContent();

            CenterContent();

            // Initialize the database.
            if (initializeOnShow)
            {
                Shown += async (_, _) =>
                    await InitializeAsync();
            }
        }

        // Initialize database and enable sign-in.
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

        // Open login without hiding the startup window.
        private void OpenRole(string role)
        {
            if (!Ready)
                return;

            control.OpenLogin(this, role);

            if (!IsDisposed && Visible)
            {
                Activate();
            }
        }
    }
}
