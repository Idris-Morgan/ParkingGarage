
using System;
using System.Globalization;
using ParkingGarage.DBconnector;
using ParkingGarage.Entity;

namespace ParkingGarage.Control
{
    public class PayControl
    {
        private readonly LoginControl loginControl;

        private int selectedTicketId;
        private string selectedCustomerUsername;

        public string LastReceipt { get; private set; }

        // Constructor
        public PayControl(LoginControl loginControl)
        {
            this.loginControl = loginControl ??
                throw new ArgumentNullException(nameof(loginControl));
        }

        // book(int, string): void
        // Select a ticket for payment.
        public void book(int ticketId, string username)
        {
            selectedTicketId = 0;
            selectedCustomerUsername = null;
            LastReceipt = null;

            if (!loginControl.HasActiveSession("Customer"))
            {
                throw new UnauthorizedAccessException(
                    "An authenticated customer session is required.");
            }

            Account account = loginControl.CurrentAccount;

            if (ticketId <= 0 ||
                !string.Equals(
                    account.GetUsername(),
                    username,
                    StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException(
                    "Invalid ticket or customer account.");
            }

            string sessionToken =
                loginControl.GetCurrentSessionToken();

            // The database checks that the ticket
            // belongs to the authenticated customer.
            Ticket ticket = DBConnector.getTicket(
                ticketId,
                sessionToken);

            if (ticket == null)
            {
                throw new InvalidOperationException(
                    "The selected ticket could not be found.");
            }

            if (string.Equals(
                ticket.GetStatus(),
                "Paid",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "This ticket has already been paid.");
            }

            selectedTicketId = ticketId;
            selectedCustomerUsername = username;
        }

        // validate(Payment): bool
        // Validate payment information.
        public bool validate(Payment payment)
        {
            if (payment == null ||
                selectedTicketId <= 0 ||
                !loginControl.HasActiveSession("Customer"))
            {
                return false;
            }

            Account account = loginControl.CurrentAccount;

            if (!string.Equals(
                account.GetUsername(),
                selectedCustomerUsername,
                StringComparison.Ordinal))
            {
                return false;
            }

            double total = payment.getTotal();
            double hours = payment.getHours();

            if (double.IsNaN(total) ||
                double.IsInfinity(total) ||
                total < 0 ||
                double.IsNaN(hours) ||
                double.IsInfinity(hours) ||
                hours <= 0)
            {
                return false;
            }

            string option = payment.getOption();
            string wallet = payment.getWallet();
            string phone = payment.getPhone();

            if (option != "mobilewallet" &&
                option != "applepay" &&
                option != "debit" &&
                option != "credit")
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(wallet) ||
                string.IsNullOrWhiteSpace(phone) ||
                phone.Length < 10 ||
                phone.Length > 15)
            {
                return false;
            }

            string sessionToken =
                loginControl.GetCurrentSessionToken();

            Ticket ticket = DBConnector.getTicket(
                selectedTicketId,
                sessionToken);

            if (ticket == null ||
                string.Equals(
                    ticket.GetStatus(),
                    "Paid",
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return Math.Round(total, 2) ==
                   Math.Round(ticket.GetAmount(), 2);
        }

        // submit(Payment): void
        // Save payment and generate receipt.
        public void submit(Payment payment)
        {
            if (!validate(payment))
            {
                throw new InvalidOperationException(
                    "Payment information is invalid, " +
                    "or the ticket is no longer available.");
            }

            string sessionToken =
                loginControl.GetCurrentSessionToken();

            int ticketId = selectedTicketId;

            // Save the payment and mark ticket paid.
            DBConnector.save(
                payment,
                ticketId,
                sessionToken);

            LastReceipt =
                "Payment successful.\n" +
                "Ticket ID: " + ticketId + "\n" +
                "Total Paid: " +
                payment.getTotal().ToString(
                    "C2", CultureInfo.CurrentCulture) + "\n" +
                "Date: " +
                DateTime.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss");

            // Clear the selected ticket after payment.
            selectedTicketId = 0;
            selectedCustomerUsername = null;
        }
    }
}
