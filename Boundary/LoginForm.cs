
using System;
using System.Drawing;
using System.Windows.Forms;
using ParkingGarage.Control;
using ParkingGarage.Entity;

namespace ParkingGarage.Boundary
{
    public sealed class LoginForm : Form
    {
        private readonly LoginControl control;
        private readonly Action<Account> onAuthenticated;

        private readonly TextBox usernameBox;
        private readonly TextBox passwordBox;
        private readonly Label feedbackLabel;

        public LoginForm(
            LoginControl control,
            string selectedRole,
            Action<Account> onAuthenticated)
        {
            this.control = control ??
                throw new ArgumentNullException(nameof(control));

            if (selectedRole != "Customer" &&
                selectedRole != "Employee")
            {
                throw new ArgumentException(
                    "Unknown user type.",
                    nameof(selectedRole));
            }

            this.onAuthenticated = onAuthenticated;

            // Window configuration
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 11);

            Text = "On-yeka Parking Spot - Login | UI v4";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(560, 500);
            MinimumSize = new Size(560, 500);

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            BackColor = Color.White;
            ForeColor = Color.Black;

            // Scrollable container for high-DPI displays
            Panel container = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White
            };

            // Rows automatically size to their contents
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 7,
                Padding = new Padding(32, 30, 32, 24),
                Margin = Padding.Empty,
                BackColor = Color.White
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            for (int i = 0; i < 7; i++)
            {
                layout.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));
            }

            // Heading
            Label heading = new Label
            {
                Text = selectedRole + " Login",
                AutoSize = true,
                Font = new Font(
                    "Segoe UI", 23, FontStyle.Bold),
                ForeColor = Color.Black,
                Margin = new Padding(0, 0, 0, 25)
            };

            layout.Controls.Add(heading, 0, 0);

            // Username label
            Label usernameLabel = new Label
            {
                Text = "Username",
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                Margin = new Padding(0, 0, 0, 8)
            };

            layout.Controls.Add(usernameLabel, 0, 1);

            // Username input
            usernameBox = new TextBox
            {
                PlaceholderText = "Enter username",
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 44,
                MaxLength = 50,
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 24)
            };

            layout.Controls.Add(usernameBox, 0, 2);

            // Password label
            Label passwordLabel = new Label
            {
                Text = "Password",
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                Margin = new Padding(0, 0, 0, 8)
            };

            layout.Controls.Add(passwordLabel, 0, 3);

            // Password input
            passwordBox = new TextBox
            {
                PlaceholderText = "Enter password",
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 44,
                MaxLength = 128,
                Font = new Font("Segoe UI", 12),
                UseSystemPasswordChar = true,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 28)
            };

            layout.Controls.Add(passwordBox, 0, 4);

            // Sign-in button
            Button submit = new Button
            {
                Text = "Sign In",
                Dock = DockStyle.Top,
                Height = 50,
                Font = new Font(
                    "Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(35, 95, 175),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 18)
            };

            submit.FlatAppearance.BorderSize = 0;
            submit.Click += (_, _) => AttemptLogin();

            layout.Controls.Add(submit, 0, 5);

            AcceptButton = submit;

            // Feedback message
            feedbackLabel = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Top,
                ForeColor = Color.Firebrick,
                Font = new Font("Segoe UI", 10),
                Margin = Padding.Empty,
                Text = ""
            };

            layout.Controls.Add(feedbackLabel, 0, 6);

            container.Controls.Add(layout);
            Controls.Add(container);

            Shown += (_, _) => usernameBox.Focus();
        }

        // Authenticate the user
        private void AttemptLogin()
        {
            feedbackLabel.Text = "";

            try
            {
                if (!control.login(
                    usernameBox.Text,
                    passwordBox.Text))
                {
                    feedbackLabel.Text =
                        "Incorrect username or password.";

                    passwordBox.Clear();
                    passwordBox.Focus();
                    return;
                }

                onAuthenticated?.Invoke(
                    control.CurrentAccount);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (System.Data.SQLite.SQLiteException)
            {
                feedbackLabel.Text =
                    "Local database unavailable. Please try again.";
            }
        }
    }
}
