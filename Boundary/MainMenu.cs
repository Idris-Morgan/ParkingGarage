
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ParkingGarage.Control;
using ParkingGarage.Entity;

namespace ParkingGarage.Boundary
{
    public class MainMenu : Form
    {
        private readonly LoginControl loginControl;
        private readonly LogoutControl logoutControl;
        private readonly Label welcomeLabel;
        private readonly DataGridView ticketGrid;

        private bool sessionEnded;

        // Shared base constructor.
        // CustomerMenu and EmployeeMenu use this.
        // It does not create another menu screen.
        protected MainMenu()
        {
            AutoScaleMode = AutoScaleMode.None;

            Font = new Font(
                "Segoe UI",
                16,
                FontStyle.Regular,
                GraphicsUnit.Pixel);

            BackColor = Color.White;
            ForeColor = Color.FromArgb(18, 42, 72);
        }

        // Preserve the existing standalone MainMenu.
        public MainMenu(LoginControl loginControl)
            : this()
        {
            this.loginControl = loginControl ??
                throw new ArgumentNullException(
                    nameof(loginControl));

            if (loginControl.CurrentAccount == null)
            {
                throw new InvalidOperationException(
                    "A user must be logged in.");
            }

            logoutControl = new LogoutControl(loginControl);

            Text = "On-yeka Parking Spot - Main Menu";
            StartPosition = FormStartPosition.CenterParent;

            ClientSize = new Size(850, 480);
            MinimumSize = new Size(680, 400);

            // Main layout
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                ColumnCount = 1,
                RowCount = 3
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 76));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 70));

            // Welcome message
            welcomeLabel = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = false,

                Font = new Font(
                    "Segoe UI",
                    24,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),

                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 4, 0, 8),
                Margin = Padding.Empty
            };

            layout.Controls.Add(welcomeLabel, 0, 0);

            // Ticket grid
            ticketGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,

                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,

                MultiSelect = false,

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,

                RowHeadersVisible = false,

                BackgroundColor = Color.White,

                RowTemplate = { Height = 36 }
            };

            ticketGrid.DefaultCellStyle.Font = new Font(
                "Segoe UI",
                15,
                FontStyle.Regular,
                GraphicsUnit.Pixel);

            ticketGrid.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    15,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel);

            ticketGrid.ColumnHeadersHeight = 40;
            ticketGrid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            ticketGrid.Columns.Add(
                "TicketId", "Ticket ID");

            ticketGrid.Columns.Add(
                "Name", "Name");

            ticketGrid.Columns.Add(
                "Entry", "Entry");

            ticketGrid.Columns.Add(
                "Exit", "Exit");

            ticketGrid.Columns.Add(
                "Amount", "Amount");

            ticketGrid.Columns.Add(
                "Status", "Status");

            layout.Controls.Add(ticketGrid, 0, 1);

            // Logout button
            Button logoutButton = new Button
            {
                Text = "Logout",
                Width = 130,
                Height = 44,

                Font = new Font(
                    "Segoe UI",
                    16,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false
            };

            logoutButton.Click += (_, _) =>
            {
                try
                {
                    logout();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        this,
                        ex.Message,
                        "Logout Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };

            FlowLayoutPanel actions =
                new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,

                    FlowDirection =
                        FlowDirection.RightToLeft,

                    Padding = new Padding(0, 10, 0, 0),

                    WrapContents = false
                };

            actions.Controls.Add(logoutButton);
            layout.Controls.Add(actions, 0, 2);

            Controls.Add(layout);

            // Only standalone MainMenu manages logout here.
            // CustomerMenu and EmployeeMenu keep their own
            // existing logout handlers.
            FormClosing += MainMenu_FormClosing;
        }

        // display(string, TicketList): void
        public void display(
            string username,
            TicketList tickets)
        {
            if (welcomeLabel == null || ticketGrid == null)
            {
                throw new InvalidOperationException(
                    "The shared base menu does not have " +
                    "a standalone ticket grid.");
            }

            if (tickets == null)
            {
                throw new ArgumentNullException(
                    nameof(tickets));
            }

            Account account = loginControl.CurrentAccount;

            if (account == null ||
                !string.Equals(
                    account.GetUsername(),
                    username,
                    StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException(
                    "The requested menu does not belong " +
                    "to the logged-in user.");
            }

            welcomeLabel.Text =
                "Welcome, " + username +
                " (" + account.GetRole() + ")";

            ticketGrid.Rows.Clear();

            foreach (Ticket ticket in tickets.GetTickets())
            {
                ticketGrid.Rows.Add(
                    ticket.GetTicketid(),
                    ticket.GetName(),
                    ticket.GetEntry(),
                    ticket.GetExit(),
                    ticket.GetAmount().ToString(
                        "C2",
                        CultureInfo.CurrentCulture),
                    ticket.GetStatus());
            }
        }

        // Standalone MainMenu logout.
        public void logout()
        {
            if (loginControl == null)
            {
                throw new InvalidOperationException(
                    "Use the role-specific menu's logout action.");
            }

            EndActiveSession();

            DialogResult = DialogResult.OK;
            Close();
        }

        // Record logout and clear the session.
        private void EndActiveSession()
        {
            if (sessionEnded)
                return;

            Account account = loginControl.CurrentAccount;

            if (account != null)
            {
                logoutControl.logout(
                    account.GetUsername());
            }

            sessionEnded = true;
        }

        // Handle closing the standalone menu.
        private void MainMenu_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (sessionEnded)
                return;

            try
            {
                EndActiveSession();
            }
            catch (Exception ex)
            {
                e.Cancel = true;

                MessageBox.Show(
                    this,
                    ex.Message,
                    "Logout Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
