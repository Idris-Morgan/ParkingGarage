
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ParkingGarage.Control;
using ParkingGarage.DBconnector;
using ParkingGarage.Entity;

namespace ParkingGarage.Boundary
{
    public class CustomerMenu : Form
    {
        private readonly LoginControl loginControl;

        private readonly FlowLayoutPanel ticketPanel;
        private readonly Label selectedTicketLabel;

        private Ticket selectedTicket;

        // Request payment for a selected ticket.
        public event Action<int> PayTicketRequested;

        public CustomerMenu(LoginControl loginControl)
        {
            this.loginControl = loginControl ??
                throw new ArgumentNullException(nameof(loginControl));

            if (!loginControl.HasActiveSession("Customer"))
            {
                throw new UnauthorizedAccessException(
                    "An authenticated customer session is required.");
            }

            // Window settings
            Text = "On-yeka Parking Spot - Customer Menu";
            StartPosition = FormStartPosition.CenterParent;

            AutoScaleMode = AutoScaleMode.None;

            Font = new Font(
                "Segoe UI", 16,
                FontStyle.Regular,
                GraphicsUnit.Pixel);

            ClientSize = new Size(720, 650);
            MinimumSize = new Size(600, 480);

            BackColor = Color.White;
            ForeColor = Color.FromArgb(18, 42, 72);

            // --------------------------------------------------
            // HEADER
            // --------------------------------------------------

            TableLayoutPanel header = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 88,
                ColumnCount = 2,
                RowCount = 1,

                Padding = new Padding(22, 12, 22, 12),
                Margin = Padding.Empty,
                BackColor = Color.White
            };

            header.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            header.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 118));

            header.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            // Application title
            Label title = new Label
            {
                Text = "On-yeka Parking Spot",

                Font = new Font(
                    "Segoe UI", 28,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),

                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = false,
                UseCompatibleTextRendering = false,

                TextAlign = ContentAlignment.MiddleLeft,
                Margin = Padding.Empty,
                Padding = new Padding(0, 4, 0, 7),

                ForeColor = Color.FromArgb(18, 42, 72)
            };

            header.Controls.Add(title, 0, 0);

            // Logout button
            Button logoutButton = new Button
            {
                Text = "Logout",

                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,

                Font = new Font(
                    "Segoe UI", 16,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                Margin = new Padding(8, 6, 0, 6),
                Padding = Padding.Empty,

                BackColor = Color.White,
                ForeColor = Color.FromArgb(18, 42, 72),

                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            logoutButton.FlatAppearance.BorderColor =
                Color.FromArgb(190, 200, 210);

            logoutButton.Click += LogoutButton_Click;

            header.Controls.Add(logoutButton, 1, 0);

            // --------------------------------------------------
            // TICKET DISPLAY
            // --------------------------------------------------

            ticketPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,

                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,

                Padding = new Padding(22, 12, 22, 12),
                Margin = Padding.Empty,

                BackColor = Color.White
            };

            // Resize ticket cards when the window changes.
            ticketPanel.Resize += (_, _) =>
                ResizeTicketCards();

            // --------------------------------------------------
            // BOTTOM SECTION
            // --------------------------------------------------

            TableLayoutPanel bottomPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 90,

                ColumnCount = 2,
                RowCount = 1,

                Padding = new Padding(22, 12, 22, 12),
                Margin = Padding.Empty,

                BackColor = Color.White
            };

            bottomPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            bottomPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 184));

            bottomPanel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            // Selected ticket message
            selectedTicketLabel = new Label
            {
                Text = "Select an unpaid ticket to continue.",

                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = false,

                Font = new Font(
                    "Segoe UI", 16,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 3, 8, 3),
                Margin = Padding.Empty,

                ForeColor = Color.FromArgb(18, 42, 72)
            };

            bottomPanel.Controls.Add(
                selectedTicketLabel, 0, 0);

            // Payment button
            Button payButton = new Button
            {
                Text = "Pay Selected Ticket",

                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = false,
                TextAlign = ContentAlignment.MiddleCenter,

                Font = new Font(
                    "Segoe UI", 16,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),

                BackColor = Color.FromArgb(35, 95, 175),
                ForeColor = Color.White,

                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(8, 6, 0, 6),
                Padding = Padding.Empty,

                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            payButton.FlatAppearance.BorderSize = 0;
            payButton.Click += PayButton_Click;

            bottomPanel.Controls.Add(payButton, 1, 0);

            // Add form sections
            Controls.Add(ticketPanel);
            Controls.Add(bottomPanel);
            Controls.Add(header);

            Load += CustomerMenu_Load;
        }

        // --------------------------------------------------
        // LOAD CUSTOMER TICKETS
        // --------------------------------------------------

        private void CustomerMenu_Load(
            object sender, EventArgs e)
        {
            LoadTickets();
        }

        public void LoadTickets()
        {
            // Remove old ticket cards.
            while (ticketPanel.Controls.Count > 0)
            {
                System.Windows.Forms.Control oldControl =
                    ticketPanel.Controls[0];

                ticketPanel.Controls.RemoveAt(0);
                oldControl.Dispose();
            }

            selectedTicket = null;

            selectedTicketLabel.Text =
                "Select an unpaid ticket to continue.";

            try
            {
                if (!loginControl.HasActiveSession("Customer"))
                {
                    throw new UnauthorizedAccessException(
                        "Your session is no longer active.");
                }

                string sessionToken =
                    loginControl.GetCurrentSessionToken();

                TicketList ticketList =
                    DBConnector.getTickets(sessionToken);

                IReadOnlyList<Ticket> tickets =
                    ticketList.GetTickets();

                if (tickets.Count == 0)
                {
                    Label emptyMessage = new Label
                    {
                        Text = "No parking tickets found.",

                        Font = new Font(
                            "Segoe UI", 18,
                            FontStyle.Regular,
                            GraphicsUnit.Pixel),

                        AutoSize = true,
                        Margin = new Padding(6, 12, 0, 0),

                        ForeColor =
                            Color.FromArgb(18, 42, 72)
                    };

                    ticketPanel.Controls.Add(emptyMessage);
                    return;
                }

                foreach (Ticket ticket in tickets)
                {
                    AddTicketCard(ticket);
                }

                ResizeTicketCards();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Unable to load your tickets.\n" +
                    ex.Message,
                    "Customer Menu Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // --------------------------------------------------
        // CREATE TICKET CARD
        // --------------------------------------------------

        private void AddTicketCard(Ticket ticket)
        {
            string exitTime =
                string.IsNullOrWhiteSpace(ticket.GetExit())
                    ? "pending"
                    : ticket.GetExit();

            Panel card = new Panel
            {
                Width = GetTicketCardWidth(),
                Height = 186,

                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,

                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(14, 12, 14, 12),

                Tag = ticket
            };

            Label ticketInformation = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = false,

                Font = new Font(
                    "Segoe UI", 17,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                TextAlign = ContentAlignment.TopLeft,
                Padding = Padding.Empty,
                Margin = Padding.Empty,

                Text =
                    $"Ticket {ticket.GetTicketid()}\n" +
                    $"Name: {ticket.GetName()}\n" +
                    $"Entry: {ticket.GetEntry()}\n" +
                    $"Exit: {exitTime}\n" +
                    $"Amount: {ticket.GetAmount():C2}\n" +
                    $"Status: {ticket.GetStatus()}"
            };

            card.Controls.Add(ticketInformation);

            // Allow selection by clicking card or text.
            card.Click += TicketCard_Click;
            ticketInformation.Click += TicketCard_Click;

            ticketPanel.Controls.Add(card);
        }

        // --------------------------------------------------
        // RESPONSIVE TICKET CARDS
        // --------------------------------------------------

        private int GetTicketCardWidth()
        {
            return Math.Max(
                260,
                ticketPanel.ClientSize.Width
                    - ticketPanel.Padding.Horizontal
                    - 22);
        }

        private void ResizeTicketCards()
        {
            int width = GetTicketCardWidth();

            foreach (System.Windows.Forms.Control item
                in ticketPanel.Controls)
            {
                if (item is Panel card)
                {
                    card.Width = width;
                }
            }
        }

        // --------------------------------------------------
        // SELECT TICKET
        // --------------------------------------------------

        private void TicketCard_Click(
            object sender, EventArgs e)
        {
            System.Windows.Forms.Control clickedControl =
                sender as System.Windows.Forms.Control;

            Panel card = clickedControl as Panel
                ?? clickedControl?.Parent as Panel;

            if (card?.Tag is not Ticket ticket)
                return;

            selectedTicket = ticket;

            if (string.Equals(
                ticket.GetStatus(),
                "Paid",
                StringComparison.OrdinalIgnoreCase))
            {
                selectedTicketLabel.Text =
                    $"Ticket {ticket.GetTicketid()} is already paid.";

                return;
            }

            selectedTicketLabel.Text =
                $"Selected Ticket: {ticket.GetTicketid()}";
        }

        // --------------------------------------------------
        // REQUEST PAYMENT
        // --------------------------------------------------

        private void PayButton_Click(
            object sender, EventArgs e)
        {
            if (selectedTicket == null)
            {
                MessageBox.Show(
                    this,
                    "Please select a ticket first.",
                    "No Ticket Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.Equals(
                selectedTicket.GetStatus(),
                "Paid",
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    this,
                    "This ticket has already been paid.",
                    "Payment Not Available",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (!loginControl.HasActiveSession("Customer"))
            {
                MessageBox.Show(
                    this,
                    "Your session has expired. Please log in again.",
                    "Session Expired",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Program.cs handles payment navigation
            // through this event.
            if (PayTicketRequested == null)
            {
                MessageBox.Show(
                    this,
                    "The payment screen has not been connected yet.",
                    "Payment Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            PayTicketRequested.Invoke(
                selectedTicket.GetTicketid());
        }

        // --------------------------------------------------
        // LOGOUT
        // --------------------------------------------------

        private void LogoutButton_Click(
            object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                this,
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                Account account =
                    loginControl.CurrentAccount;

                if (account == null)
                {
                    throw new InvalidOperationException(
                        "No customer is currently logged in.");
                }

                LogoutControl logoutControl =
                    new LogoutControl(loginControl);

                logoutControl.logout(
                    account.GetUsername());

                MessageBox.Show(
                    this,
                    "You have successfully logged out!",
                    "Logout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Logout failed.\n" + ex.Message,
                    "Logout Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
