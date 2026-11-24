using System;

namespace ParkingGarage.Entity
{
    public class Account
    {
        private int accountid;
        private string username;
        private string passwordHash;
        private string role;

        public Account(
            int accountid,
            string username,
            string passwordHash,
            string role)
        {
            SetAccountid(accountid);
            SetUsername(username);
            SetPasswordHash(passwordHash);
            SetRole(role);
        }

        public int GetAccountid()
        {
            return accountid;
        }

        public void SetAccountid(int accountid)
        {
            if (accountid <= 0)
                throw new ArgumentException("Invalid account ID.");

            this.accountid = accountid;
        }

        public string GetUsername()
        {
            return username;
        }

        public void SetUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                username.Length > 50 ||
                username.Length < 3)
            {
                throw new ArgumentException("Invalid username.");
            }

            this.username = username.Trim();
        }

        public string GetPasswordHash()
        {
            return passwordHash;
        }

        public void SetPasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash required.");

            this.passwordHash = passwordHash;
        }

        public string GetRole()
        {
            return role;
        }

        public void SetRole(string role)
        {
            if (role != "Customer" && role != "Employee")
                throw new ArgumentException("Invalid account role.");

            this.role = role;
        }
    }
}
