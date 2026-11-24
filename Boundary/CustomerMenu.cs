
using System;
using System.Drawing;
using System.Windows.Forms;
using ParkingGarage.Control;

namespace ParkingGarage.View
{
    public class CustomerMenu : Form
    {
        private readonly ICustomerMenuControl customerControl;
        private readonly string sessionToken;

        private readonly FlowLayoutPanel ticketPanel;
        private readonly Label selectedTicketLabel;
        private CustomerTicketInfo selectedTicket;

        public event Action<int> PayTicketRequested;

        public CustomerMenu(
            ICustomerMenuControl customerControl,
            string sessionToken)
        {
            this.customerControl = customerControl
                ?? throw new ArgumentNullException(
                    nameof(customerControl));

            if (string.IsNullOrWhiteSpace(sessionToken))
                throw new ArgumentException(
                    "A valid session is required.",
                    nameof(sessionToken));

            this.sessionToken = sessionToken;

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

        // Load customer tickets
        private void CustomerMenu_Load(
            object sender, EventArgs e)
        {
            LoadTickets();
        }

        private void LoadTickets()
        {
            ticketPanel.Controls.Clear();
            selectedTicket = null;

            selectedTicketLabel.Text =
                "Select an unpaid ticket to continue.";

            try
            {
                var tickets =
                    customerControl.GetCustomerTickets(
                        sessionToken);

                if (tickets == null || tickets.Count == 0)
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

                foreach (CustomerTicketInfo ticket in tickets)
                {
                    AddTicketCard(ticket);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load your tickets.\n" +
                    ex.Message,
                    "Customer Menu Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Create an individual ticket card
        private void AddTicketCard(
            CustomerTicketInfo ticket)
        {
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
                    $"Ticket {ticket.TicketId}\n" +
                    $"Name: {ticket.CustomerName}\n" +
                    $"Entry: {ticket.EntryTime}\n" +
                    $"Exit: {ticket.ExitTime}\n" +
                    $"Amount: {ticket.Amount:C2}\n" +
                    $"Status: {ticket.Status}"
            };

            card.Controls.Add(ticketInformation);

            // Allow selecting the ticket by clicking its card
            card.Click += TicketCard_Click;
            ticketInformation.Click += TicketCard_Click;

            ticketPanel.Controls.Add(card);
        }

        // Select a ticket
        private void TicketCard_Click(
            object sender, EventArgs e)
        {
            Control clickedControl = sender as Control;

            Panel card = clickedControl as Panel
                ?? clickedControl?.Parent as Panel;

            if (card?.Tag is not CustomerTicketInfo ticket)
                return;

            selectedTicket = ticket;

            if (ticket.Status.Equals(
                "Paid",
                StringComparison.OrdinalIgnoreCase))
            {
                selectedTicketLabel.Text =
                    $"Ticket {ticket.TicketId} is already paid.";

                return;
            }

            selectedTicketLabel.Text =
                $"Selected Ticket: {ticket.TicketId}";
        }

        // Continue to payment
        private void PayButton_Click(
            object sender, EventArgs e)
        {
            if (selectedTicket == null)
            {
                MessageBox.Show(
                    "Please select a ticket first.",
                    "No Ticket Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (selectedTicket.Status.Equals(
                "Paid",
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "This ticket has already been paid.",
                    "Payment Not Available",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            PayTicketRequested?.Invoke(
                selectedTicket.TicketId);
        }

        // Logout
        private void LogoutButton_Click(
            object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                customerControl.Logout(sessionToken);

                MessageBox.Show(
                    "You have successfully logged out!",
                    "Logout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Logout failed.\n" + ex.Message,
                    "Logout Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
