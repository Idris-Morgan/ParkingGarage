using System;
using System.Globalization;
using ParkingGarage.DBconnector;
using ParkingGarage.Entity;

namespace ParkingGarage.Control
{
    // Payment use case controller (RAD Figure 4.5).
    // Uses the LoginControl instance that authenticated the customer.
    public class PayControl
    {
        private readonly LoginControl loginControl;
        private int selectedTicketId;
        private string selectedCustomerUsername;

        public string LastReceipt { get; private set; }

        public PayControl(LoginControl loginControl)
        {
            this.loginControl = loginControl ??
                throw new ArgumentNullException(nameof(loginControl));
        }

        // book(int, string): void
        // Record the outstanding ticket selected by this authenticated customer.
        public void book(int ticketId, string username)
        {
            selectedTicketId = 0;
            selectedCustomerUsername = null;
            LastReceipt = null;

            Account account = loginControl.CurrentAccount;
            if (account == null || account.GetRole() != "Customer" ||
                !string.Equals(account.GetUsername(), username,
                    StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException(
                    "An authenticated customer account is required.");
            }

            if (ticketId <= 0)
                throw new ArgumentException("Invalid ticket ID.", nameof(ticketId));

            Ticket ticket = FindCustomerTicket(username, ticketId);
            if (ticket == null || IsPaid(ticket))
            {
                throw new InvalidOperationException(
                    "Ticket not found, not owned by this customer, or already paid.");
            }

            selectedTicketId = ticketId;
            selectedCustomerUsername = username;
        }

        // validate(Payment): bool
        public bool validate(Payment payment)
        {
            if (payment == null || !CustomerSessionIsValid())
                return false;

            double total = payment.getTotal();
            double hours = payment.getHours();
            string option = payment.getOption();
            string wallet = payment.getWallet();
            string phone = payment.getPhone();

            if (double.IsNaN(total) || double.IsInfinity(total) || total < 0 ||
                double.IsNaN(hours) || double.IsInfinity(hours) || hours <= 0 ||
                string.IsNullOrWhiteSpace(wallet) ||
                string.IsNullOrWhiteSpace(phone) ||
                phone.Length < 10 || phone.Length > 15)
                return false;

            // The PayForm implements the RAD's simulated mobile-wallet flow.
            if (option != "mobilewallet" && option != "applepay")
                return false;

            if (wallet != "Apple Pay" && wallet != "Google Wallet")
                return false;

            Ticket ticket = FindCustomerTicket(
                selectedCustomerUsername, selectedTicketId);

            if (ticket == null || IsPaid(ticket))
                return false;

            // Price may have changed since the form was opened.
            return Math.Round(total, 2, MidpointRounding.AwayFromZero) ==
                   Math.Round(ticket.GetAmount(), 2, MidpointRounding.AwayFromZero);
        }

        // submit(Payment): void
        public void submit(Payment payment)
        {
            if (!validate(payment))
                throw new InvalidOperationException(
                    "Invalid payment details or ticket no longer available.");

            int paidTicketId = selectedTicketId;

            // DBConnector handles the payment INSERT and ticket status UPDATE
            // together in one SQLite transaction.
            DBConnector.save(payment, paidTicketId, loginControl.GetCurrentSessionToken());

            LastReceipt = "Payment successful.\n" +
                "Ticket #: " + paidTicketId + "\n" +
                "Total: $" + payment.getTotal().ToString(
                    "F2", CultureInfo.InvariantCulture) + "\n" +
                "Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // Do not allow another submission without choosing a new ticket.
            selectedTicketId = 0;
            selectedCustomerUsername = null;
        }

        private bool CustomerSessionIsValid()
        {
            Account account = loginControl.CurrentAccount;
            return selectedTicketId > 0 &&
                   account != null &&
                   account.GetRole() == "Customer" &&
                   string.Equals(account.GetUsername(),
                       selectedCustomerUsername, StringComparison.Ordinal);
        }

        private static Ticket FindCustomerTicket(string username, int ticketId)
        {
            TicketList tickets = DBConnector.getTickets(username);
            foreach (Ticket ticket in tickets.GetTickets())
            {
                if (ticket.GetTicketid() == ticketId)
                    return ticket;
            }
            return null;
        }

        private static bool IsPaid(Ticket ticket)
        {
            return string.Equals(ticket.GetStatus(), "Paid",
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
