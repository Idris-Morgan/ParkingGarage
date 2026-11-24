
using System;
using System.Security.Cryptography;
using ParkingGarage.DBconnector;
using ParkingGarage.Entity;

namespace ParkingGarage.Control
{
    public class LoginControl
    {
        private Account currentAccount;
        private string currentSessionTOken;



        // The UI uses this to select CustomerMenu or EmployeeMenu.
        public Account CurrentAccount
        {
            get { return currentAccount; }
        }
        public string GetCurrentSessionToken()
        {
            return currentSessionTOken
        }

        // login(string, string): bool
        public bool login(string username, string password)
        {
           if(currentSessionTOken != null)
                return false;
            CurrentAccount = null;
            username =(username ?? "").Trim();

            if(!validateInput(username, password))
            {
                DBConnector.saveFailedLogin(username, password);
                return false;
            }
            Account account = DBConnector.getUser(username);

            if (!authenticate(password, account)) {
                DBConnector.saveFailedLogin(username);
                return false;
            
            }
            string newSessionToken = DBConnector.CreateSession(account.GetAccountid());

            try
            {
                DBConnector.saveLogin(account.GetUsername());
            }
            catch
            {
                DBConnector.RevokeSession(newSessionToken);
                throw;
            }
            currentSessionTOken = newSessionToken;

            currentAccount = account;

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
            if (account == null || string.IsNullOrEmpty(password))
                return false;

            return PasswordHasher.VerifyPassword(
                password, account.GetPasswordHash());
        }

        // Clear the authenticated user's session after logout.
        // Called by LogoutControl.endSession().
        public void ClearSession()
        {
            currentSessionTOken = null;
            currentAccount = null;
        }
    }

    // Supporting helper: the RAD requires password hashes, not plaintext.
    public static class PasswordHasher
    {
        private const int Iterations = 150000;

        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length > 128)
                throw new ArgumentException(
                    "Password must contain 1 to 128 characters.");

            byte[] salt = new byte[16];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return "PBKDF2-SHA256$" + Iterations + "$" +
                    Convert.ToBase64String(salt) + "$" +
                    Convert.ToBase64String(hash);
            }
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(storedHash))
                return false;

            try
            {
                string[] parts = storedHash.Split('$');

                if (parts.Length != 4 || parts[0] != "PBKDF2-SHA256")
                    return false;

                int iterations;

                if (!int.TryParse(parts[1], out iterations) ||
                    iterations < 10000 ||
                    iterations > 1000000)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);

                if (salt.Length != 16 || expected.Length != 32)
                    return false;

                using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                    password, salt, iterations, HashAlgorithmName.SHA256))
                {
                    byte[] actual = pbkdf2.GetBytes(32);

                    int difference = 0;

                    for (int i = 0; i < expected.Length; i++)
                    {
                        difference |= actual[i] ^ expected[i];
                    }

                    return difference == 0;
                }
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
