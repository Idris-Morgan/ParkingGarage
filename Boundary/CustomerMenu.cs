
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

        // Event used to request payment for a selected ticket.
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

            // Form settings
            Text = "On-yeka Parking Spot - Customer Menu";
            Size = new Size(650, 650);
            MinimumSize = new Size(550, 450);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            // Header
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            Label title = new Label
            {
                Text = "On-yeka Parking Spot",
                Font = new Font(
                    "Arial", 17, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 18)
            };

            Button logoutButton = new Button
            {
                Text = "Logout",
                Size = new Size(90, 32),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Right,
                Location = new Point(
                    ClientSize.Width - 115, 16)
            };

            logoutButton.Click += LogoutButton_Click;

            header.Controls.Add(title);
            header.Controls.Add(logoutButton);

            // Ticket display area
            ticketPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(15),
                BackColor = Color.White
            };

            // Bottom section
            Panel bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                Padding = new Padding(12)
            };

            selectedTicketLabel = new Label
            {
                Text = "Select an unpaid ticket to continue.",
                AutoSize = true,
                Location = new Point(15, 22)
            };

            Button payButton = new Button
            {
                Text = "Pay Selected Ticket",
                Size = new Size(150, 35),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Right,
                Location = new Point(
                    ClientSize.Width - 180, 12)
            };

            payButton.Click += PayButton_Click;

            bottomPanel.Controls.Add(selectedTicketLabel);
            bottomPanel.Controls.Add(payButton);

            // Add controls to form
            Controls.Add(ticketPanel);
            Controls.Add(bottomPanel);
            Controls.Add(header);

            Load += CustomerMenu_Load;
        }

        // Load customer tickets when menu opens
        private void CustomerMenu_Load(
            object sender, EventArgs e)
        {
            LoadTickets();
        }

        // Retrieve tickets using authenticated session
        public void LoadTickets()
        {
            ticketPanel.Controls.Clear();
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
                            "Arial", 12, FontStyle.Regular),
                        AutoSize = true,
                        Margin = new Padding(10)
                    };

                    ticketPanel.Controls.Add(emptyMessage);
                    return;
                }

                foreach (Ticket ticket in tickets)
                {
                    AddTicketCard(ticket);
                }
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

        // Create a ticket card
        private void AddTicketCard(Ticket ticket)
        {
            string exitTime =
                string.IsNullOrWhiteSpace(ticket.GetExit())
                    ? "pending"
                    : ticket.GetExit();

            Panel card = new Panel
            {
                Width = 560,
                Height = 150,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Margin = new Padding(5, 5, 5, 10),
                Padding = new Padding(10),
                Tag = ticket
            };

            Label ticketInformation = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 11),
                Text =
                    $"Ticket {ticket.GetTicketid()}\n" +
                    $"Name: {ticket.GetName()}\n" +
                    $"Entry: {ticket.GetEntry()}\n" +
                    $"Exit: {exitTime}\n" +
                    $"Amount: {ticket.GetAmount():C2}\n" +
                    $"Status: {ticket.GetStatus()}"
            };

            card.Controls.Add(ticketInformation);

            // Select ticket by clicking its card
            card.Click += TicketCard_Click;
            ticketInformation.Click += TicketCard_Click;

            ticketPanel.Controls.Add(card);
        }

        // Select a ticket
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

        // Request payment for selected ticket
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

            // Payment form must be connected by the application.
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

        // Logout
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
                Account account = loginControl.CurrentAccount;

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
