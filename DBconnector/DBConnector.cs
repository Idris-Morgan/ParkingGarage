using System.Data.Common;
using System.Globalization;
using ParkingGarage.Entity;

namespace ParkingGarage.DBconnector
{
    public sealed partial class DBConnector
    {
        // The application host supplies a new SQLite connection to the garage database.
        private readonly Func<DbConnection> createConnection;

        public DBConnector(Func<DbConnection> createConnection)
        {
            this.createConnection = createConnection ?? throw new ArgumentNullException(nameof(createConnection));
        }

        public IReadOnlyList<Ticket> GetOutstandingTickets()
        {
            using DbConnection connection = createConnection();
            connection.Open();
            using DbCommand command = connection.CreateCommand();
            command.CommandText = """
                SELECT t.TicId, a.Name, t.enttime, t.exittime, t.price, t.status
                FROM Ticket AS t
                JOIN Account AS a ON a.username = t.accId
                WHERE t.status = @status COLLATE NOCASE
                ORDER BY t.TicId
                """;
            SetParameter(command, "@status", "not paid");

            using DbDataReader reader = command.ExecuteReader();
            List<Ticket> tickets = new();
            while (reader.Read())
            {
                tickets.Add(new Ticket(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetString(3),
                    Convert.ToDecimal(reader.GetValue(4), CultureInfo.InvariantCulture),
                    reader.GetString(5)));
            }

            return tickets;
        }

        public bool TryUpdateOutstandingTicketPrice(Ticket ticket, decimal newPrice)
        {
            using DbConnection connection = createConnection();
            connection.Open();
            using DbCommand command = connection.CreateCommand();
            // Match the original price and outstanding status to avoid overwriting a newer edit or payment.
            command.CommandText = """
                UPDATE Ticket
                SET price = @newPrice
                WHERE TicId = @ticketId AND status = @status COLLATE NOCASE AND price = @originalPrice
                """;
            SetParameter(command, "@newPrice", newPrice);
            SetParameter(command, "@ticketId", ticket.Id);
            SetParameter(command, "@status", "not paid");
            SetParameter(command, "@originalPrice", ticket.Amount);
            return command.ExecuteNonQuery() == 1;
        }

        private static void SetParameter(DbCommand command, string name, object value)
        {
            DbParameter parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value;
            command.Parameters.Add(parameter);
        }
    }
}
