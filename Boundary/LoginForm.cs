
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
            StartPosition = FormStartPosition.CenterParent;

            ClientSize = new Size(540, 470);
            MinimumSize = new Size(540, 470);

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            AutoScaleMode = AutoScaleMode.Dpi;

            BackColor = Color.White;
            ForeColor = Color.Black;
            Font = new Font("Segoe UI", 11);

            // Main layout - automatically stacks controls
            FlowLayoutPanel layout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(32, 30, 32, 24),
                BackColor = Color.White
            };

            // Login heading
            Label heading = new Label
            {
                Text = selectedRole + " Login",
                AutoSize = true,
                Font = new Font(
                    "Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.Black,
                Margin = new Padding(0, 0, 0, 28)
            };

            layout.Controls.Add(heading);

            // Username label
            Label usernameLabel = new Label
            {
                Text = "Username",
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                Margin = new Padding(0, 0, 0, 8)
            };

            layout.Controls.Add(usernameLabel);

            // Username input
            usernameBox = new TextBox
            {
                PlaceholderText = "Enter username",
                Font = new Font("Segoe UI", 12),
                MaxLength = 50,
                Width = 460,
                Margin = new Padding(0, 0, 0, 22),
                BorderStyle = BorderStyle.FixedSingle
            };

            layout.Controls.Add(usernameBox);

            // Password label
            Label passwordLabel = new Label
            {
                Text = "Password",
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                Margin = new Padding(0, 0, 0, 8)
            };

            layout.Controls.Add(passwordLabel);

            // Password input
            passwordBox = new TextBox
            {
                PlaceholderText = "Enter password",
                Font = new Font("Segoe UI", 12),
                UseSystemPasswordChar = true,
                MaxLength = 128,
                Width = 460,
                Margin = new Padding(0, 0, 0, 25),
                BorderStyle = BorderStyle.FixedSingle
            };

            layout.Controls.Add(passwordBox);

            // Sign-in button
            Button submit = new Button
            {
                Text = "Sign In",
                Width = 460,
                Height = 48,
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

            layout.Controls.Add(submit);
            AcceptButton = submit;

            // Login feedback
            feedbackLabel = new Label
            {
                AutoSize = true,
                ForeColor = Color.Firebrick,
                Font = new Font("Segoe UI", 10),
                Margin = new Padding(0, 0, 0, 10),
                Text = ""
            };

            layout.Controls.Add(feedbackLabel);

            // Adjust control widths for display scaling
            layout.Resize += (_, _) =>
            {
                int availableWidth = Math.Max(
                    250,
                    layout.ClientSize.Width
                    - layout.Padding.Horizontal
                    - SystemInformation.VerticalScrollBarWidth
                    - 4);

                usernameBox.Width = availableWidth;
                passwordBox.Width = availableWidth;
                submit.Width = availableWidth;

                feedbackLabel.MaximumSize =
                    new Size(availableWidth, 0);
            };

            Controls.Add(layout);

            Shown += (_, _) => usernameBox.Focus();
        }

        // Authenticate user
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
