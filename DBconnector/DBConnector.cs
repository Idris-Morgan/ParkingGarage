using System;
using System.Data.SQLite;
using System.IO;
using ParkingGarage.Entity;

namespace ParkingGarage.DBconnector
{
    public static class DBConnector
    {
        private static readonly string ConnectionString =
            "Data Source=" + Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "garage.db") + ";Version=3;";

        private static SQLiteConnection OpenConnection()
        {
            SQLiteConnection connection = new SQLiteConnection(ConnectionString);
            try
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand("PRAGMA foreign_keys = ON;", connection))
                {
                    command.ExecuteNonQuery();
                }
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        // Database initialization (original connector's method name).
        public static void InitializeDB()
        {
            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                string[] tables =
                {
                    @"CREATE TABLE IF NOT EXISTS ACCOUNT (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        USERNAME TEXT NOT NULL UNIQUE,
                        NAME TEXT NOT NULL,
                        PASSWORD TEXT NOT NULL,
                        ROLE TEXT NOT NULL CHECK (ROLE IN ('Customer', 'Employee'))
                    );",
                    @"CREATE TABLE IF NOT EXISTS SESSIONLOGLOGIN (
                        LOGID INTEGER PRIMARY KEY AUTOINCREMENT,
                        ACCOUNT_ID INTEGER,
                        ATTEMPTED_USERNAME TEXT NOT NULL,
                        DATE TEXT NOT NULL,
                        TIME TEXT NOT NULL,
                        LOGSTATUS TEXT NOT NULL CHECK (LOGSTATUS IN ('Successful', 'Failed')),
                        FOREIGN KEY (ACCOUNT_ID) REFERENCES ACCOUNT(ID)
                    );",
                    @"CREATE TABLE IF NOT EXISTS SESSIONLOGLOGOUT (
                        LOGID INTEGER PRIMARY KEY AUTOINCREMENT,
                        ACCOUNT_ID INTEGER NOT NULL,
                        DATE TEXT NOT NULL,
                        TIME TEXT NOT NULL,
                        LOGSTATUS TEXT NOT NULL,
                        FOREIGN KEY (ACCOUNT_ID) REFERENCES ACCOUNT(ID)
                    );",
                    @"CREATE TABLE IF NOT EXISTS TICKET (
                        TICID INTEGER PRIMARY KEY AUTOINCREMENT,
                        ACCOUNT_ID INTEGER NOT NULL,
                        PRICE REAL NOT NULL CHECK (PRICE >= 0),
                        STATUS TEXT NOT NULL DEFAULT 'Not Paid',
                        ENTTIME TEXT NOT NULL,
                        EXTTIME TEXT NOT NULL DEFAULT '',
                        FOREIGN KEY (ACCOUNT_ID) REFERENCES ACCOUNT(ID)
                    );",
                    @"CREATE TABLE IF NOT EXISTS PAYMENT (
                        PAYID INTEGER PRIMARY KEY AUTOINCREMENT,
                        TICKID INTEGER NOT NULL UNIQUE,
                        TOTAL REAL NOT NULL CHECK (TOTAL >= 0),
                        OPTION TEXT NOT NULL,
                        WALLET TEXT NOT NULL,
                        PHONE TEXT NOT NULL,
                        HOURS REAL NOT NULL CHECK (HOURS > 0),
                        FOREIGN KEY (TICKID) REFERENCES TICKET(TICID)
                    );",
                    // The RAD requires the employee's reason for changing a ticket price.
                    @"CREATE TABLE IF NOT EXISTS TICKET_EDIT_LOG (
                        EDITID INTEGER PRIMARY KEY AUTOINCREMENT,
                        TICKID INTEGER NOT NULL,
                        EMPLOYEE_ID INTEGER NOT NULL,
                        OLD_PRICE REAL NOT NULL,
                        NEW_PRICE REAL NOT NULL,
                        REASON TEXT NOT NULL,
                        EDITED_AT TEXT NOT NULL,
                        FOREIGN KEY (TICKID) REFERENCES TICKET(TICID),
                        FOREIGN KEY (EMPLOYEE_ID) REFERENCES ACCOUNT(ID)
                    );"
                };

                foreach (string sql in tables)
                {
                    using (SQLiteCommand command = new SQLiteCommand(sql, connection, transaction))
                    {
                        command.ExecuteNonQuery();
                    }
                }
                transaction.Commit();
            }
        }

        // Alias for initializeDB() on the class diagram.
        public static void initializeDB()
        {
            InitializeDB();
        }

        // Optional setup helper: create users before attempting to log in.
        // passwordHash must come from PasswordHasher.HashPassword().
        public static void createAccount(string username, string name, string passwordHash, string role)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Length > 50 ||
                string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(passwordHash) ||
                !passwordHash.StartsWith("PBKDF2-SHA256$", StringComparison.Ordinal) ||
                (role != "Customer" && role != "Employee"))
            {
                throw new ArgumentException("Invalid account information.");
            }

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"INSERT INTO ACCOUNT (USERNAME, NAME, PASSWORD, ROLE)
                  VALUES (@username, @name, @password, @role);", connection))
            {
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@password", passwordHash);
                command.Parameters.AddWithValue("@role", role);
                command.ExecuteNonQuery();
            }
        }

        // getUser(string): Account
        public static Account getUser(string username)
        {
            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"SELECT ID, USERNAME, PASSWORD, ROLE
                  FROM ACCOUNT WHERE USERNAME = @username;", connection))
            {
                command.Parameters.AddWithValue("@username", username);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new Account(
                        Convert.ToInt32(reader["ID"]),
                        reader["USERNAME"].ToString(),
                        reader["PASSWORD"].ToString(),
                        reader["ROLE"].ToString()
                    );
                }
            }
        }

        // getTicket(int): Ticket
        public static Ticket getTicket(int id)
        {
            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"SELECT T.TICID, A.NAME, T.PRICE, T.STATUS, T.ENTTIME, T.EXTTIME
                  FROM TICKET T
                  INNER JOIN ACCOUNT A ON A.ID = T.ACCOUNT_ID
                  WHERE T.TICID = @id;", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? ReadTicket(reader) : null;
                }
            }
        }

        // getTickets(string): TicketList
        // Customer: own tickets. Employee: all tickets awaiting payment/editing.
        public static TicketList getTickets(string username)
        {
            TicketList tickets = new TicketList();
            Account account = getUser(username);
            if (account == null)
                return tickets;

            string sql = account.GetRole() == "Employee"
                ? @"SELECT T.TICID, A.NAME, T.PRICE, T.STATUS, T.ENTTIME, T.EXTTIME
                    FROM TICKET T INNER JOIN ACCOUNT A ON A.ID = T.ACCOUNT_ID
                    WHERE T.STATUS COLLATE NOCASE <> 'Paid'
                    ORDER BY T.TICID;"
                : @"SELECT T.TICID, A.NAME, T.PRICE, T.STATUS, T.ENTTIME, T.EXTTIME
                    FROM TICKET T INNER JOIN ACCOUNT A ON A.ID = T.ACCOUNT_ID
                    WHERE T.ACCOUNT_ID = @accountId
                    ORDER BY T.TICID;";

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(sql, connection))
            {
                if (account.GetRole() == "Customer")
                    command.Parameters.AddWithValue("@accountId", account.GetAccountid());

                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        tickets.Add(ReadTicket(reader));
                }
            }
            return tickets;
        }

        private static Ticket ReadTicket(SQLiteDataReader reader)
        {
            return new Ticket(
                Convert.ToInt32(reader["TICID"]),
                reader["NAME"].ToString(),
                reader["ENTTIME"].ToString(),
                reader["EXTTIME"].ToString(),
                Convert.ToDouble(reader["PRICE"]),
                reader["STATUS"].ToString()
            );
        }

        // The class diagram says save(Payment), but Payment has no ticket ID.
        // Pass the selected ticket ID from PayControl.
        public static void save(Payment payment, int ticketId)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));
            if (ticketId <= 0)
                throw new ArgumentException("Invalid ticket ID.");
            if (double.IsNaN(payment.getTotal()) || double.IsInfinity(payment.getTotal()) ||
                payment.getTotal() < 0 ||
                double.IsNaN(payment.getHours()) || double.IsInfinity(payment.getHours()) ||
                payment.getHours() <= 0)
            {
                throw new ArgumentException("Invalid payment amount or parking hours.");
            }

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                double price;
                using (SQLiteCommand find = new SQLiteCommand(
                    @"SELECT PRICE FROM TICKET
                      WHERE TICID = @id AND STATUS COLLATE NOCASE <> 'Paid';",
                    connection, transaction))
                {
                    find.Parameters.AddWithValue("@id", ticketId);
                    object result = find.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        throw new InvalidOperationException("Ticket not found or already paid.");
                    price = Convert.ToDouble(result);
                }

                if (Math.Round(payment.getTotal(), 2, MidpointRounding.AwayFromZero)
                    != Math.Round(price, 2, MidpointRounding.AwayFromZero))
                    throw new InvalidOperationException("Payment does not match ticket balance.");

                using (SQLiteCommand insert = new SQLiteCommand(
                    @"INSERT INTO PAYMENT (TICKID, TOTAL, OPTION, WALLET, PHONE, HOURS)
                      VALUES (@ticket, @total, @option, @wallet, @phone, @hours);",
                    connection, transaction))
                {
                    insert.Parameters.AddWithValue("@ticket", ticketId);
                    insert.Parameters.AddWithValue("@total", payment.getTotal());
                    insert.Parameters.AddWithValue("@option", payment.getOption());
                    insert.Parameters.AddWithValue("@wallet", payment.getWallet());
                    insert.Parameters.AddWithValue("@phone", payment.getPhone());
                    insert.Parameters.AddWithValue("@hours", payment.getHours());
                    insert.ExecuteNonQuery();
                }

                using (SQLiteCommand update = new SQLiteCommand(
                    @"UPDATE TICKET SET STATUS = 'Paid'
                      WHERE TICID = @id AND STATUS COLLATE NOCASE <> 'Paid';",
                    connection, transaction))
                {
                    update.Parameters.AddWithValue("@id", ticketId);
                    if (update.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Could not mark ticket as paid.");
                }
                transaction.Commit();
            }
        }

        // The RAD requires a reason; the diagram's update(Ticket) omits it.
        public static void update(Ticket ticket, string reason, string employeeUsername)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket));
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Ticket edit reason is required.");
            if (double.IsNaN(ticket.GetAmount()) || double.IsInfinity(ticket.GetAmount()) ||
                ticket.GetAmount() < 0)
                throw new ArgumentException("Invalid ticket price.");

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                int employeeId;
                using (SQLiteCommand findEmployee = new SQLiteCommand(
                    @"SELECT ID FROM ACCOUNT
                      WHERE USERNAME = @username AND ROLE = 'Employee';",
                    connection, transaction))
                {
                    findEmployee.Parameters.AddWithValue("@username", employeeUsername);
                    object result = findEmployee.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        throw new UnauthorizedAccessException("Employee account required.");
                    employeeId = Convert.ToInt32(result);
                }

                double oldPrice;
                using (SQLiteCommand findTicket = new SQLiteCommand(
                    @"SELECT PRICE FROM TICKET
                      WHERE TICID = @id AND STATUS COLLATE NOCASE <> 'Paid';",
                    connection, transaction))
                {
                    findTicket.Parameters.AddWithValue("@id", ticket.GetTicketid());
                    object result = findTicket.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        throw new InvalidOperationException("Ticket not found or already paid.");
                    oldPrice = Convert.ToDouble(result);
                }

                using (SQLiteCommand change = new SQLiteCommand(
                    @"UPDATE TICKET SET PRICE = @price WHERE TICID = @id;",
                    connection, transaction))
                {
                    change.Parameters.AddWithValue("@price", ticket.GetAmount());
                    change.Parameters.AddWithValue("@id", ticket.GetTicketid());
                    if (change.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Ticket update failed.");
                }

                using (SQLiteCommand audit = new SQLiteCommand(
                    @"INSERT INTO TICKET_EDIT_LOG
                      (TICKID, EMPLOYEE_ID, OLD_PRICE, NEW_PRICE, REASON, EDITED_AT)
                      VALUES (@ticket, @employee, @old, @new, @reason, @edited);",
                    connection, transaction))
                {
                    audit.Parameters.AddWithValue("@ticket", ticket.GetTicketid());
                    audit.Parameters.AddWithValue("@employee", employeeId);
                    audit.Parameters.AddWithValue("@old", oldPrice);
                    audit.Parameters.AddWithValue("@new", ticket.GetAmount());
                    audit.Parameters.AddWithValue("@reason", reason.Trim());
                    audit.Parameters.AddWithValue("@edited", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fffffff"));
                    audit.ExecuteNonQuery();
                }
                transaction.Commit();
            }
        }

        // saveLogin(string): void
        public static void saveLogin(string username)
        {
            SaveLoginAttempt(username, "Successful");
        }

        // Extra method required to record failed attempts from the RAD.
        public static void saveFailedLogin(string username)
        {
            SaveLoginAttempt(username, "Failed");
        }

        private static void SaveLoginAttempt(string username, string status)
        {
            username = username ?? "";
            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"INSERT INTO SESSIONLOGLOGIN
                  (ACCOUNT_ID, ATTEMPTED_USERNAME, DATE, TIME, LOGSTATUS)
                  VALUES ((SELECT ID FROM ACCOUNT WHERE USERNAME = @username),
                          @username, @date, @time, @status);", connection))
            {
                DateTime now = DateTime.Now;
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@date", now.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@time", now.ToString("HH:mm:ss.fffffff"));
                command.Parameters.AddWithValue("@status", status);
                command.ExecuteNonQuery();
            }
        }

        // saveLogout(string): bool; LogoutControl must also end the active session.
        public static bool saveLogout(string username)
        {
            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"INSERT INTO SESSIONLOGLOGOUT (ACCOUNT_ID, DATE, TIME, LOGSTATUS)
                  SELECT ID, @date, @time, 'Logged Out'
                  FROM ACCOUNT WHERE USERNAME = @username;", connection))
            {
                DateTime now = DateTime.Now;
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@date", now.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@time", now.ToString("HH:mm:ss.fffffff"));
                return command.ExecuteNonQuery() == 1;
            }
        }
    }
}
