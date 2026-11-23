
using System;

namespace ParkingGarage.Entity
{
    public class Account
    {
        // Private Attributes
        private int accountid;
        private string username;
        private string passwordHash;
        private string role;

        // Constructor
        public Account(int accountid, string username,
                       string passwordHash, string role)
        {
            SetAccountid(accountid);
            SetUsername(username);
            SetPasswordHash(passwordHash);
            SetRole(role);
        }

        // Account ID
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

        // Username
        public string GetUsername()
        {
            return username;
        }

        public void SetUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                username.Length > 50)
                throw new ArgumentException("Invalid username.");

            this.username = username;
        }

        // Password Hash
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

        // Role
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
