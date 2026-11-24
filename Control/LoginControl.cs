
using System;
using System.Security.Cryptography;
using ParkingGarage.DBconnector;
using ParkingGarage.Entity;

namespace ParkingGarage.Control
{
    public class LoginControl
    {
        private Account currentAccount;
        private string currentSessionToken;

        // Current authenticated account
        public Account CurrentAccount
        {
            get { return currentAccount; }
        }

        // Get the current session token
        public string GetCurrentSessionToken()
        {
            return currentSessionToken;
        }

        // Check whether an active session exists
        // for the specified account role.
        public bool HasActiveSession(string requiredRole)
        {
            if (currentAccount == null ||
                string.IsNullOrWhiteSpace(currentSessionToken))
            {
                return false;
            }

            if (!string.Equals(
                currentAccount.GetRole(),
                requiredRole,
                StringComparison.Ordinal))
            {
                return false;
            }

            return DBConnector.ValidateSession(
                currentSessionToken);
        }

        // login(string, string): bool
        public bool login(string username, string password)
        {
            // Prevent logging in again while a valid
            // authenticated session is active.
            if (currentAccount != null &&
                !string.IsNullOrWhiteSpace(currentSessionToken) &&
                DBConnector.ValidateSession(currentSessionToken))
            {
                return false;
            }

            // Clear any previous inactive session.
            ClearSession();

            username = (username ?? "").Trim();

            // Validate username and password input.
            if (!validateInput(username, password))
            {
                DBConnector.saveFailedLogin(username);
                return false;
            }

            // Retrieve account from the database.
            Account account = DBConnector.getUser(username);

            // Verify the password.
            if (!authenticate(password, account))
            {
                DBConnector.saveFailedLogin(username);
                return false;
            }

            // Create a new session for the account.
            string newSessionToken =
                DBConnector.CreateSession(
                    account.GetAccountid());

            try
            {
                // Record successful login.
                DBConnector.saveLogin(account.GetUsername());
            }
            catch
            {
                // Revoke the token if login logging fails.
                DBConnector.RevokeSession(newSessionToken);
                throw;
            }

            // Store the authenticated session.
            currentAccount = account;
            currentSessionToken = newSessionToken;

            return true;
        }

        // validateInput(string, string): bool
        public bool validateInput(string username, string password)
        {
            return !string.IsNullOrWhiteSpace(username)
                && username.Length <= 50
                && !string.IsNullOrEmpty(password)
                && password.Length <= 128;
        }

        // authenticate(string, Account): bool
        public bool authenticate(string password, Account account)
        {
            if (account == null ||
                string.IsNullOrEmpty(password))
            {
                return false;
            }

            return PasswordHasher.VerifyPassword(
                password,
                account.GetPasswordHash());
        }

        // Clear the local authenticated session.
        // Database token revocation is handled by LogoutControl.
        public void ClearSession()
        {
            currentSessionToken = null;
            currentAccount = null;
        }
    }

    // Supporting helper for password hashing.
    public static class PasswordHasher
    {
        private const int Iterations = 150000;

        // Hash a password using PBKDF2-SHA256.
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password) ||
                password.Length > 128)
            {
                throw new ArgumentException(
                    "Password must contain 1 to 128 characters.");
            }

            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                32);

            return "PBKDF2-SHA256$" +
                Iterations + "$" +
                Convert.ToBase64String(salt) + "$" +
                Convert.ToBase64String(hash);
        }

        // Verify a password against the stored hash.
        public static bool VerifyPassword(
            string password,
            string storedHash)
        {
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            try
            {
                string[] parts = storedHash.Split('$');

                if (parts.Length != 4 ||
                    parts[0] != "PBKDF2-SHA256")
                {
                    return false;
                }

                if (!int.TryParse(parts[1], out int iterations) ||
                    iterations < 10000 ||
                    iterations > 1000000)
                {
                    return false;
                }

                byte[] salt =
                    Convert.FromBase64String(parts[2]);

                byte[] expected =
                    Convert.FromBase64String(parts[3]);

                if (salt.Length != 16 ||
                    expected.Length != 32)
                {
                    return false;
                }

                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    32);

                return CryptographicOperations.FixedTimeEquals(
                    actual,
                    expected);
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }
    }
}
