using System.Data.Common;
using System.Globalization;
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
            this.loginControl = loginControl ?? throw new ArgumentNullException(nameof(loginControl));
        }

        public IReadOnlyList<Ticket> GetOutstandingTickets() => DBConnector.getTickets(loginControl.CurrentAccount.GetUsername()).GetTickets();

        // Returns an error message on failure, or null once the price change is saved.
        public string Submit(Ticket ticket, string price, string reason)
        {
            ArgumentNullException.ThrowIfNull(ticket);

            const NumberStyles priceFormat = NumberStyles.AllowDecimalPoint | NumberStyles.AllowCurrencySymbol
                | NumberStyles.AllowLeadingSign | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;
            if (!decimal.TryParse(price, priceFormat, CultureInfo.CurrentCulture, out decimal amount)
                || amount < 0 || amount != decimal.Round(amount, 2))
            {
                return "Enter a nonnegative price with at most two decimal places.";
            }

            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > MaxReasonLength)
                return $"Enter a reason of up to {MaxReasonLength} characters.";

            // The RAD ticket schema stores the updated price and has no field for the reason.
            try
            {
                DBConnector.update(new Ticket(ticket.GetTicketid(),ticket.GetName(),ticket.GetEntry(),ticket.GetExit(),(double)amount, ticket.GetStatus()), reason, loginControl.CurrentAccount.GetUsername());
                return null;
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
    }
}
