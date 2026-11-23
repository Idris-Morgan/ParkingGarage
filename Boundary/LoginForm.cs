using System;
using System.Drawing;
using System.Windows.Forms;
using ParkingGarage.Control;
using ParkingGarage.Entity;

namespace ParkingGarage.Boundary
{
    // Optional UI boundary: use this only if your team has not already built LoginForm.
    public sealed class LoginForm : Form
    {
        private readonly LoginControl control;
        private readonly Action<Account> onAuthenticated;
        private readonly TextBox usernameBox;
        private readonly TextBox passwordBox;
        private readonly Label feedbackLabel;

        public LoginForm(LoginControl control, string selectedRole,
            Action<Account> onAuthenticated)
        {
            this.control = control ?? throw new ArgumentNullException(nameof(control));
            if (selectedRole != "Customer" && selectedRole != "Employee")
                throw new ArgumentException("Unknown user type.", nameof(selectedRole));
            this.onAuthenticated = onAuthenticated;

            Text = "On-yeka Parking Spot - Login";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(390, 270);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22),
                ColumnCount = 1,
                RowCount = 6
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            layout.Controls.Add(new Label
            {
                Text = selectedRole + " login", Dock = DockStyle.Fill,
                Font = new Font(Font.FontFamily, 15, FontStyle.Bold)
            });

            usernameBox = new TextBox { PlaceholderText = "Username", Dock = DockStyle.Fill, MaxLength = 50 };
            passwordBox = new TextBox { PlaceholderText = "Password", Dock = DockStyle.Fill,
                UseSystemPasswordChar = true, MaxLength = 128 };
            layout.Controls.Add(usernameBox);
            layout.Controls.Add(passwordBox);

            Button submit = new Button { Text = "Sign in", Dock = DockStyle.Fill };
            submit.Click += (_, _) => AttemptLogin();
            layout.Controls.Add(submit);
            AcceptButton = submit;

            feedbackLabel = new Label { Dock = DockStyle.Fill, ForeColor = Color.Firebrick, AutoSize = true };
            layout.Controls.Add(feedbackLabel);
            Controls.Add(layout);
        }

        private void AttemptLogin()
        {
            try
            {
                if (!control.login(usernameBox.Text, passwordBox.Text))
                {
                    feedbackLabel.Text = "Incorrect username or password.";
                    passwordBox.Clear();
                    return;
                }

                // Stored account role is authoritative, not the startup selection.
                // The caller chooses CustomerMenu or EmployeeMenu using GetRole().
                onAuthenticated?.Invoke(control.CurrentAccount);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (System.Data.SQLite.SQLiteException)
            {
                feedbackLabel.Text = "Local database unavailable. Please try again.";
            }
        }
    }
}
