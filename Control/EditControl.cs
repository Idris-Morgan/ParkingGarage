using System.Data.Common;
using System.Globalization;
using ParkingGarage.DBconnector;
using ParkingGarage.Entity;

namespace ParkingGarage.Control
{
    public sealed class EditControl
    {
        internal const int MaxReasonLength = 500;
        private readonly DBConnector database;

        public EditControl(DBConnector database)
        {
            this.database = database ?? throw new ArgumentNullException(nameof(database));
        }

        public IReadOnlyList<Ticket> GetOutstandingTickets() => database.GetOutstandingTickets();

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
                return database.TryUpdateOutstandingTicketPrice(ticket, amount)
                    ? null
                    : "This ticket changed or is no longer outstanding. Close this form and select it again.";
            }
            catch (DbException)
            {
                return "The price could not be saved. Try again.";
            }
        }
    }
}
