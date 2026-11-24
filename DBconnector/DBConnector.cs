
using System;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Globalization;
using ParkingGarage.Entity;

namespace ParkingGarage.DBconnector
{
    public static class DBConnector
    {
        // Database location:
        // C:\Users\<User>\AppData\Local\ParkingGarage\garage.db
        private static readonly string DatabaseDirectory =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "ParkingGarage"
            );

        private static readonly string DatabasePath =
            Path.Combine(DatabaseDirectory, "garage.db");

        private static readonly string ConnectionString =
            "Data Source=" + DatabasePath + ";Version=3;";

        // Open SQLite connection
        private static SQLiteConnection OpenConnection()
        {
            Directory.CreateDirectory(DatabaseDirectory);

            SQLiteConnection connection =
                new SQLiteConnection(ConnectionString);

            connection.Open();

            using (SQLiteCommand command =
                new SQLiteCommand(connection))
            {
                command.CommandText = "PRAGMA foreign_keys = ON;";
                command.ExecuteNonQuery();

                command.CommandText = "PRAGMA busy_timeout = 5000;";
                command.ExecuteNonQuery();
            }

            return connection;
        }

        // Initialize Database
        public static void InitializeDB()
        {
            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteTransaction transaction =
                connection.BeginTransaction())
            {
                string[] tables =
                {
                    @"CREATE TABLE IF NOT EXISTS ACCOUNT (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        USERNAME TEXT NOT NULL UNIQUE,
                        NAME TEXT NOT NULL,
                        PASSWORD TEXT NOT NULL,
                        ROLE TEXT NOT NULL
                            CHECK (ROLE IN ('Customer', 'Employee'))
                    );",

                    @"CREATE TABLE IF NOT EXISTS SESSIONLOGLOGIN (
                        LOGID INTEGER PRIMARY KEY AUTOINCREMENT,
                        ACCOUNT_ID INTEGER,
                        ATTEMPTED_USERNAME TEXT NOT NULL,
                        DATE TEXT NOT NULL,
                        TIME TEXT NOT NULL,
                        LOGSTATUS TEXT NOT NULL
                            CHECK (LOGSTATUS IN ('Successful', 'Failed')),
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
                    );",

                    @"CREATE TABLE IF NOT EXISTS USERSESSION (
                        SESSION_ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        ACCOUNT_ID INTEGER NOT NULL,
                        TOKEN_HASH TEXT NOT NULL UNIQUE,
                        CREATED_AT TEXT NOT NULL,
                        EXPIRES_AT TEXT NOT NULL,
                        IS_REVOKED INTEGER NOT NULL DEFAULT 0
                            CHECK (IS_REVOKED IN (0, 1)),
                        FOREIGN KEY (ACCOUNT_ID) REFERENCES ACCOUNT(ID)
                    );",

                    @"CREATE INDEX IF NOT EXISTS
                        IDX_USERSESSION_ACCOUNT
                        ON USERSESSION(ACCOUNT_ID);"
                };

                foreach (string sql in tables)
                {
                    using (SQLiteCommand command =
                        new SQLiteCommand(
                            sql, connection, transaction))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
            }
        }

        // Alias matching the original class design
        public static void initializeDB()
        {
            InitializeDB();
        }



        // --------------------------------------------------
        // PASSWORD SECURITY
        // --------------------------------------------------

        // Generate a secure password hash.
        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException(
                    "Password cannot be empty.");

            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                PasswordIterations,
                HashAlgorithmName.SHA256,
                32);

            return "PBKDF2-SHA256$" +
                PasswordIterations + "$" +
                Convert.ToBase64String(salt) + "$" +
                Convert.ToBase64String(hash);
        }

        // Verify a password against its stored hash.
        public static bool VerifyPassword(
            string password,
            string storedHash)
        {
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrWhiteSpace(storedHash))
                return false;

            try
            {
                string[] parts = storedHash.Split('$');

                if (parts.Length != 4 ||
                    parts[0] != "PBKDF2-SHA256")
                    return false;

                if (!int.TryParse(
                    parts[1],
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out int iterations))
                    return false;

                // Prevent invalid or excessive iteration values.
                if (iterations < 100000 || iterations > 1000000)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash =
                    Convert.FromBase64String(parts[3]);

                if (salt.Length != 16 || expectedHash.Length != 32)
                    return false;

                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    32);

                return CryptographicOperations.FixedTimeEquals(
                    actualHash,
                    expectedHash);
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        // --------------------------------------------------
        // ACCOUNT METHODS
        // --------------------------------------------------

        // Create Account (Setup).
        // passwordHash must be generated using HashPassword().
        public static void createAccount(
            string username,
            string name,
            string passwordHash,
            string role)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                username.Length > 50 ||
                string.IsNullOrWhiteSpace(name) ||
                name.Length > 100 ||
                string.IsNullOrWhiteSpace(passwordHash) ||
                !VerifyStoredHashFormat(passwordHash) ||
                (role != "Customer" && role != "Employee"))
            {
                throw new ArgumentException(
                    "Invalid account information.");
            }

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"INSERT INTO ACCOUNT
                  (USERNAME, NAME, PASSWORD, ROLE)
                  VALUES (@username, @name, @password, @role);",
                connection))
            {
                command.Parameters.AddWithValue(
                    "@username", username.Trim());

                command.Parameters.AddWithValue(
                    "@name", name.Trim());

                command.Parameters.AddWithValue(
                    "@password", passwordHash);

                command.Parameters.AddWithValue(
                    "@role", role);

                command.ExecuteNonQuery();
            }
        }

        // Check that a password hash has the expected format.
        private static bool VerifyStoredHashFormat(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                return false;

            string[] parts = passwordHash.Split('$');

            if (parts.Length != 4 ||
                parts[0] != "PBKDF2-SHA256")
                return false;

            if (!int.TryParse(parts[1], out int iterations) ||
                iterations < 100000 ||
                iterations > 1000000)
                return false;

            try
            {
                return Convert.FromBase64String(parts[2]).Length == 16 &&
                       Convert.FromBase64String(parts[3]).Length == 32;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // Get User.
        public static Account getUser(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"SELECT ID, USERNAME, PASSWORD, ROLE
                  FROM ACCOUNT
                  WHERE USERNAME = @username;",
                connection))
            {
                command.Parameters.AddWithValue(
                    "@username", username.Trim());

                using (SQLiteDataReader reader =
                    command.ExecuteReader())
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

        // --------------------------------------------------
        // SESSION MANAGEMENT
        // --------------------------------------------------

        // Create a session after the Login Controller
        // has successfully verified the user's password.
        // Returns the raw session token to the application.
        public static string CreateSession(int accountId)
        {
            if (accountId <= 0)
                throw new ArgumentException("Invalid account ID.");

            byte[] tokenBytes = RandomNumberGenerator.GetBytes(32);

            string sessionToken = Convert.ToBase64String(tokenBytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');

            string tokenHash = HashSessionToken(sessionToken);

            DateTime now = DateTime.UtcNow;
            DateTime expires = now.AddHours(SessionLifetimeHours);

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteTransaction transaction =
                connection.BeginTransaction())
            {
                // Confirm the account exists.
                using (SQLiteCommand check = new SQLiteCommand(
                    @"SELECT COUNT(*)
                      FROM ACCOUNT
                      WHERE ID = @id;",
                    connection,
                    transaction))
                {
                    check.Parameters.AddWithValue("@id", accountId);

                    if (Convert.ToInt32(check.ExecuteScalar()) != 1)
                        throw new InvalidOperationException(
                            "Account does not exist.");
                }

                using (SQLiteCommand command = new SQLiteCommand(
                    @"INSERT INTO USERSESSION
                      (ACCOUNT_ID, TOKEN_HASH, CREATED_AT, EXPIRES_AT)
                      VALUES
                      (@accountId, @tokenHash, @created, @expires);",
                    connection,
                    transaction))
                {
                    command.Parameters.AddWithValue(
                        "@accountId", accountId);

                    command.Parameters.AddWithValue(
                        "@tokenHash", tokenHash);

                    command.Parameters.AddWithValue(
                        "@created", now.ToString("O"));

                    command.Parameters.AddWithValue(
                        "@expires", expires.ToString("O"));

                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }

            // Only the original token is returned.
            // The database stores its SHA-256 hash.
            return sessionToken;
        }

        // Validate a session token.
        public static bool ValidateSession(string sessionToken)
        {
            if (string.IsNullOrWhiteSpace(sessionToken))
                return false;

            string tokenHash = HashSessionToken(sessionToken);

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"SELECT COUNT(*)
                  FROM USERSESSION
                  WHERE TOKEN_HASH = @tokenHash
                  AND IS_REVOKED = 0
                  AND EXPIRES_AT > @now;",
                connection))
            {
                command.Parameters.AddWithValue(
                    "@tokenHash", tokenHash);

                command.Parameters.AddWithValue(
                    "@now", DateTime.UtcNow.ToString("O"));

                return Convert.ToInt32(
                    command.ExecuteScalar()) == 1;
            }
        }

        // Revoke a session during logout.
        public static bool RevokeSession(string sessionToken)
        {
            if (string.IsNullOrWhiteSpace(sessionToken))
                return false;

            string tokenHash = HashSessionToken(sessionToken);

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"UPDATE USERSESSION
                  SET IS_REVOKED = 1
                  WHERE TOKEN_HASH = @tokenHash
                  AND IS_REVOKED = 0;",
                connection))
            {
                command.Parameters.AddWithValue(
                    "@tokenHash", tokenHash);

                return command.ExecuteNonQuery() == 1;
            }
        }

        // Hash the session token before storing or searching.
        private static string HashSessionToken(string token)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(token);
            byte[] hash = SHA256.HashData(bytes);

            return Convert.ToHexString(hash);
        }

        // --------------------------------------------------
        // TICKET METHODS
        // --------------------------------------------------

        // Get Ticket.
        public static Ticket getTicket(int id)
        {
            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"SELECT T.TICID, A.NAME, T.PRICE,
                         T.STATUS, T.ENTTIME, T.EXTTIME
                  FROM TICKET T
                  INNER JOIN ACCOUNT A
                    ON A.ID = T.ACCOUNT_ID
                  WHERE T.TICID = @id;",
                connection))
            {
                command.Parameters.AddWithValue("@id", id);

                using (SQLiteDataReader reader =
                    command.ExecuteReader())
                {
                    return reader.Read()
                        ? ReadTicket(reader)
                        : null;
                }
            }
        }

        // Get Tickets.
        public static TicketList getTickets(string username)
        {
            TicketList tickets = new TicketList();

            Account account = getUser(username);

            if (account == null)
                return tickets;

            string sql = account.GetRole() == "Employee"
                ? @"SELECT T.TICID, A.NAME, T.PRICE,
                           T.STATUS, T.ENTTIME, T.EXTTIME
                    FROM TICKET T
                    INNER JOIN ACCOUNT A
                        ON A.ID = T.ACCOUNT_ID
                    WHERE T.STATUS COLLATE NOCASE <> 'Paid'
                    ORDER BY T.TICID;"
                : @"SELECT T.TICID, A.NAME, T.PRICE,
                           T.STATUS, T.ENTTIME, T.EXTTIME
                    FROM TICKET T
                    INNER JOIN ACCOUNT A
                        ON A.ID = T.ACCOUNT_ID
                    WHERE T.ACCOUNT_ID = @accountId
                    ORDER BY T.TICID;";

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command =
                new SQLiteCommand(sql, connection))
            {
                if (account.GetRole() == "Customer")
                {
                    command.Parameters.AddWithValue(
                        "@accountId", account.GetAccountid());
                }

                using (SQLiteDataReader reader =
                    command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tickets.Add(ReadTicket(reader));
                    }
                }
            }

            return tickets;
        }

        // Convert Database Record to Ticket.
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

        // --------------------------------------------------
        // PAYMENT METHODS
        // --------------------------------------------------

        // Save Payment.
        public static void save(Payment payment, int ticketId)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

            if (ticketId <= 0)
                throw new ArgumentException("Invalid ticket ID.");

            if (double.IsNaN(payment.getTotal()) ||
                double.IsInfinity(payment.getTotal()) ||
                payment.getTotal() < 0 ||
                double.IsNaN(payment.getHours()) ||
                double.IsInfinity(payment.getHours()) ||
                payment.getHours() <= 0)
            {
                throw new ArgumentException(
                    "Invalid payment amount or parking hours.");
            }

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteTransaction transaction =
                connection.BeginTransaction())
            {
                double price;

                using (SQLiteCommand find = new SQLiteCommand(
                    @"SELECT PRICE
                      FROM TICKET
                      WHERE TICID = @id
                      AND STATUS COLLATE NOCASE <> 'Paid';",
                    connection, transaction))
                {
                    find.Parameters.AddWithValue("@id", ticketId);

                    object result = find.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        throw new InvalidOperationException(
                            "Ticket not found or already paid.");
                    }

                    price = Convert.ToDouble(result);
                }

                if (Math.Round(payment.getTotal(), 2) !=
                    Math.Round(price, 2))
                {
                    throw new InvalidOperationException(
                        "Payment does not match ticket balance.");
                }

                using (SQLiteCommand insert = new SQLiteCommand(
                    @"INSERT INTO PAYMENT
                      (TICKID, TOTAL, OPTION, WALLET, PHONE, HOURS)
                      VALUES
                      (@ticket, @total, @option, @wallet,
                       @phone, @hours);",
                    connection, transaction))
                {
                    insert.Parameters.AddWithValue(
                        "@ticket", ticketId);

                    insert.Parameters.AddWithValue(
                        "@total", payment.getTotal());

                    insert.Parameters.AddWithValue(
                        "@option", payment.getOption());

                    insert.Parameters.AddWithValue(
                        "@wallet", payment.getWallet());

                    insert.Parameters.AddWithValue(
                        "@phone", payment.getPhone());

                    insert.Parameters.AddWithValue(
                        "@hours", payment.getHours());

                    insert.ExecuteNonQuery();
                }

                using (SQLiteCommand update = new SQLiteCommand(
                    @"UPDATE TICKET
                      SET STATUS = 'Paid'
                      WHERE TICID = @id
                      AND STATUS COLLATE NOCASE <> 'Paid';",
                    connection, transaction))
                {
                    update.Parameters.AddWithValue(
                        "@id", ticketId);

                    if (update.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException(
                            "Could not mark ticket as paid.");
                    }
                }

                transaction.Commit();
            }
        }

        // --------------------------------------------------
        // EMPLOYEE TICKET EDITING
        // --------------------------------------------------

        // Update Ticket.
        public static void update(
            Ticket ticket,
            string reason,
            string employeeUsername)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket));

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException(
                    "Ticket edit reason is required.");

            if (double.IsNaN(ticket.GetAmount()) ||
                double.IsInfinity(ticket.GetAmount()) ||
                ticket.GetAmount() < 0)
            {
                throw new ArgumentException(
                    "Invalid ticket price.");
            }

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteTransaction transaction =
                connection.BeginTransaction())
            {
                int employeeId;

                using (SQLiteCommand findEmployee =
                    new SQLiteCommand(
                    @"SELECT ID FROM ACCOUNT
                      WHERE USERNAME = @username
                      AND ROLE = 'Employee';",
                    connection, transaction))
                {
                    findEmployee.Parameters.AddWithValue(
                        "@username", employeeUsername);

                    object result = findEmployee.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        throw new UnauthorizedAccessException(
                            "Employee account required.");

                    employeeId = Convert.ToInt32(result);
                }

                double oldPrice;

                using (SQLiteCommand findTicket = new SQLiteCommand(
                    @"SELECT PRICE FROM TICKET
                      WHERE TICID = @id
                      AND STATUS COLLATE NOCASE <> 'Paid';",
                    connection, transaction))
                {
                    findTicket.Parameters.AddWithValue(
                        "@id", ticket.GetTicketid());

                    object result = findTicket.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        throw new InvalidOperationException(
                            "Ticket not found or already paid.");

                    oldPrice = Convert.ToDouble(result);
                }

                using (SQLiteCommand change = new SQLiteCommand(
                    @"UPDATE TICKET
                      SET PRICE = @price
                      WHERE TICID = @id;",
                    connection, transaction))
                {
                    change.Parameters.AddWithValue(
                        "@price", ticket.GetAmount());

                    change.Parameters.AddWithValue(
                        "@id", ticket.GetTicketid());

                    if (change.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException(
                            "Ticket update failed.");
                }

                using (SQLiteCommand audit = new SQLiteCommand(
                    @"INSERT INTO TICKET_EDIT_LOG
                      (TICKID, EMPLOYEE_ID, OLD_PRICE,
                       NEW_PRICE, REASON, EDITED_AT)
                      VALUES
                      (@ticket, @employee, @old, @new,
                       @reason, @edited);",
                    connection, transaction))
                {
                    audit.Parameters.AddWithValue(
                        "@ticket", ticket.GetTicketid());

                    audit.Parameters.AddWithValue(
                        "@employee", employeeId);

                    audit.Parameters.AddWithValue(
                        "@old", oldPrice);

                    audit.Parameters.AddWithValue(
                        "@new", ticket.GetAmount());

                    audit.Parameters.AddWithValue(
                        "@reason", reason.Trim());

                    audit.Parameters.AddWithValue(
                        "@edited", DateTime.UtcNow.ToString("O"));

                    audit.ExecuteNonQuery();
                }

                transaction.Commit();
            }
        }

        // --------------------------------------------------
        // LOGIN AND LOGOUT HISTORY
        // --------------------------------------------------

        // Save Successful Login.
        public static void saveLogin(string username)
        {
            SaveLoginAttempt(username, "Successful");
        }

        // Save Failed Login.
        public static void saveFailedLogin(string username)
        {
            SaveLoginAttempt(username, "Failed");
        }

        // Record Login Attempt.
        private static void SaveLoginAttempt(
            string username,
            string status)
        {
            username = username ?? "";

            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"INSERT INTO SESSIONLOGLOGIN
                  (ACCOUNT_ID, ATTEMPTED_USERNAME,
                   DATE, TIME, LOGSTATUS)
                  VALUES
                  ((SELECT ID FROM ACCOUNT
                    WHERE USERNAME = @username),
                   @username, @date, @time, @status);",
                connection))
            {
                DateTime now = DateTime.Now;

                command.Parameters.AddWithValue(
                    "@username", username);

                command.Parameters.AddWithValue(
                    "@date", now.ToString("yyyy-MM-dd"));

                command.Parameters.AddWithValue(
                    "@time", now.ToString("HH:mm:ss.fffffff"));

                command.Parameters.AddWithValue(
                    "@status", status);

                command.ExecuteNonQuery();
            }
        }

        // Save Logout.
        // Session revocation is performed separately using
        // RevokeSession(sessionToken).
        public static bool saveLogout(string username)
        {
            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"INSERT INTO SESSIONLOGLOGOUT
                  (ACCOUNT_ID, DATE, TIME, LOGSTATUS)
                  SELECT ID, @date, @time, 'Logged Out'
                  FROM ACCOUNT
                  WHERE USERNAME = @username;",
                connection))
            {
                DateTime now = DateTime.Now;

                command.Parameters.AddWithValue(
                    "@username", username);

                command.Parameters.AddWithValue(
                    "@date", now.ToString("yyyy-MM-dd"));

                command.Parameters.AddWithValue(
                    "@time", now.ToString("HH:mm:ss.fffffff"));

                return command.ExecuteNonQuery() == 1;
            }
        }
    }
}

    }
}
