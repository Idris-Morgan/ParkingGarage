
using System;
using System.Data.Common;
using System.Globalization;
using System.Collections.Generic;
using ParkingGarage.DBconnector;
using ParkingGarage.Entity;

namespace ParkingGarage.Control
{
    public sealed class EditControl
    {
        internal const int MaxReasonLength = 500;

        private readonly LoginControl loginControl;

        public EditControl(LoginControl loginControl)
        {
            this.loginControl = loginControl
                ?? throw new ArgumentNullException(
                    nameof(loginControl));
        }

        // Retrieve outstanding customer tickets.
        public IReadOnlyList<Ticket> GetOutstandingTickets()
        {
            Account account = RequireEmployee();

            return DBConnector
                .getTickets(account.GetUsername())
                .GetTickets();
        }

        // Validate and submit the ticket modification.
        public string Submit(Ticket ticket, string price, string reason)
        {
            ArgumentNullException.ThrowIfNull(ticket);

            const NumberStyles priceFormat =
                NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowCurrencySymbol |
                NumberStyles.AllowLeadingSign |
                NumberStyles.AllowLeadingWhite |
                NumberStyles.AllowTrailingWhite;

            if (!decimal.TryParse(
                    price,
                    priceFormat,
                    CultureInfo.CurrentCulture,
                    out decimal amount)
                || amount < 0
                || amount != decimal.Round(amount, 2))
            {
                return "Enter a nonnegative price with at most two decimal places.";
            }

            if (string.IsNullOrWhiteSpace(reason) ||
                reason.Trim().Length > MaxReasonLength)
            {
                return $"Enter a reason of up to {MaxReasonLength} characters.";
            }

            try
            {
                Account account = RequireEmployee();

                Ticket updatedTicket = new Ticket(
                    ticket.GetTicketid(),
                    ticket.GetName(),
                    ticket.GetEntry(),
                    ticket.GetExit(),
                    (double)amount,
                    ticket.GetStatus()
                );

                // Store the updated price and reason in SQLite.
                DBConnector.update(
                    updatedTicket,
                    reason.Trim(),
                    account.GetUsername());

                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return "An authenticated employee session is required.";
            }
            catch (DbException)
            {
                return "The price could not be saved. Try again.";
            }
            catch (InvalidOperationException)
            {
                return "This ticket changed or is no longer outstanding. Close this form and select it again.";
            }
        }

        // Verify employee authorization.
        private Account RequireEmployee()
        {
            if (!loginControl.HasActiveSession("Employee"))
            {
                throw new UnauthorizedAccessException(
                    "An authenticated employee session is required.");
            }

            return loginControl.CurrentAccount;
        }
    }
}
