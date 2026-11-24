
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
            Text = "On-yeka Parking Spot - Login";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(460, 430);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            AutoScaleMode = AutoScaleMode.Dpi;

            BackColor = Color.White;
            ForeColor = Color.Black;
            Font = new Font("Segoe UI", 11);

            // Main layout
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 7,
                Padding = new Padding(28, 24, 28, 24),
                BackColor = Color.White
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 76));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 54));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 26));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 54));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 58));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            // Login heading
            Label heading = new Label
            {
                Text = selectedRole + " Login",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font(
                    "Segoe UI", 22, FontStyle.Bold),
                Margin = Padding.Empty
            };

            layout.Controls.Add(heading, 0, 0);

            // Username label
            Label usernameLabel = new Label
            {
                Text = "Username",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = Padding.Empty
            };

            layout.Controls.Add(usernameLabel, 0, 1);

            // Username field
            usernameBox = new TextBox
            {
                PlaceholderText = "Enter username",
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 12),
                MaxLength = 50,
                Margin = new Padding(0, 7, 0, 0)
            };

            layout.Controls.Add(usernameBox, 0, 2);

            // Password label
            Label passwordLabel = new Label
            {
                Text = "Password",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = Padding.Empty
            };

            layout.Controls.Add(passwordLabel, 0, 3);

            // Password field
            passwordBox = new TextBox
            {
                PlaceholderText = "Enter password",
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 12),
                UseSystemPasswordChar = true,
                MaxLength = 128,
                Margin = new Padding(0, 7, 0, 0)
            };

            layout.Controls.Add(passwordBox, 0, 4);

            // Sign-in button
            Button submit = new Button
            {
                Text = "Sign In",
                Dock = DockStyle.Fill,
                Font = new Font(
                    "Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(35, 95, 175),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 10, 0, 4)
            };

            submit.FlatAppearance.BorderSize = 0;

            submit.Click += (_, _) => AttemptLogin();

            layout.Controls.Add(submit, 0, 5);

            AcceptButton = submit;

            // Feedback message
            feedbackLabel = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.Firebrick,
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", 10),
                Margin = new Padding(0, 14, 0, 0)
            };

            layout.Controls.Add(feedbackLabel, 0, 6);

            Controls.Add(layout);

            Shown += (_, _) => usernameBox.Focus();
        }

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

                // The stored account role determines
                // which menu Program.cs opens.
                onAuthenticated?.Invoke(control.CurrentAccount);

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
