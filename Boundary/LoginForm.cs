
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

        private readonly Panel contentPanel;
        private readonly Panel usernameFrame;
        private readonly Panel passwordFrame;

        private readonly Label headingLabel;
        private readonly Label usernameLabel;
        private readonly Label passwordLabel;
        private readonly Label feedbackLabel;

        private readonly TextBox usernameBox;
        private readonly TextBox passwordBox;
        private readonly Button signInButton;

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

            // Window settings
            Text = "On-yeka Parking Spot - Login";
            StartPosition = FormStartPosition.CenterParent;

            AutoScaleMode = AutoScaleMode.None;

            ClientSize = new Size(580, 470);
            FormBorderStyle = FormBorderStyle.FixedDialog;

            MaximizeBox = false;
            MinimizeBox = false;

            // Allow the login window to appear in the taskbar.
            ShowInTaskbar = true;

            BackColor = Color.White;
            ForeColor = Color.FromArgb(18, 42, 72);

            Font = new Font(
                "Segoe UI",
                17,
                FontStyle.Regular,
                GraphicsUnit.Pixel);

            // Main container
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = false
            };

            Controls.Add(contentPanel);

            // Login heading
            headingLabel = new Label
            {
                Text = selectedRole + " Login",
                Font = new Font(
                    "Segoe UI",
                    30,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),
                AutoSize = false,
                AutoEllipsis = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(18, 42, 72)
            };

            contentPanel.Controls.Add(headingLabel);

            // Username label
            usernameLabel = new Label
            {
                Text = "Username",
                Font = new Font(
                    "Segoe UI",
                    17,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };

            contentPanel.Controls.Add(usernameLabel);

            // Username textbox
            usernameBox = new TextBox
            {
                PlaceholderText = "Enter username",
                Font = new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),
                BorderStyle = BorderStyle.None,
                AutoSize = false,
                MaxLength = 50,
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            usernameFrame = CreateInputFrame(usernameBox);
            contentPanel.Controls.Add(usernameFrame);

            // Password label
            passwordLabel = new Label
            {
                Text = "Password",
                Font = new Font(
                    "Segoe UI",
                    17,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };

            contentPanel.Controls.Add(passwordLabel);

            // Password textbox
            passwordBox = new TextBox
            {
                PlaceholderText = "Enter password",
                Font = new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),
                BorderStyle = BorderStyle.None,
                AutoSize = false,
                UseSystemPasswordChar = true,
                MaxLength = 128,
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            passwordFrame = CreateInputFrame(passwordBox);
            contentPanel.Controls.Add(passwordFrame);

            // Sign-in button
            signInButton = new Button
            {
                Text = "Sign In",
                Font = new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                BackColor = Color.FromArgb(35, 95, 175),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            signInButton.FlatAppearance.BorderSize = 0;

            signInButton.Click += (_, _) => AttemptLogin();

            contentPanel.Controls.Add(signInButton);

            AcceptButton = signInButton;

            // Login feedback
            feedbackLabel = new Label
            {
                Text = "",
                Font = new Font(
                    "Segoe UI",
                    16,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),
                ForeColor = Color.Firebrick,
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter
            };

            contentPanel.Controls.Add(feedbackLabel);

            // Keep fields centered
            contentPanel.Resize += (_, _) =>
                UpdateLayout();

            UpdateLayout();

            Shown += (_, _) => usernameBox.Focus();
        }

        // Create permanent textbox borders
        private static Panel CreateInputFrame(TextBox input)
        {
            Panel frame = new Panel
            {
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Padding = new Padding(12, 10, 12, 10)
            };

            frame.Controls.Add(input);

            return frame;
        }

        // Position login controls
        private void UpdateLayout()
        {
            int fieldWidth = Math.Min(
                500,
                contentPanel.ClientSize.Width - 60);

            int left =
                (contentPanel.ClientSize.Width - fieldWidth) / 2;

            headingLabel.SetBounds(
                left, 28, fieldWidth, 56);

            usernameLabel.SetBounds(
                left, 105, fieldWidth, 26);

            usernameFrame.SetBounds(
                left, 138, fieldWidth, 50);

            passwordLabel.SetBounds(
                left, 211, fieldWidth, 26);

            passwordFrame.SetBounds(
                left, 244, fieldWidth, 50);

            signInButton.SetBounds(
                left, 319, fieldWidth, 52);

            feedbackLabel.SetBounds(
                left, 389, fieldWidth, 48);
        }

        // Authenticate user
        private void AttemptLogin()
        {
            feedbackLabel.Text = "";

            try
            {
                bool authenticated = control.login(
                    usernameBox.Text,
                    passwordBox.Text);

                if (!authenticated)
                {
                    feedbackLabel.Text =
                        "Incorrect username or password.";

                    passwordBox.Clear();
                    passwordBox.Focus();
                    return;
                }

                // Notify Program.cs of successful authentication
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
