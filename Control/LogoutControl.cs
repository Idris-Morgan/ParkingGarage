using System;
using ParkingGarage.DBconnector;
using ParkingGarage.Entity;

namespace ParkingGarage.Control
{
    public class LogoutControl
    {
        private readonly LoginControl loginControl;

        public LogoutControl(LoginControl loginControl)
        {
            this.loginControl = loginControl
                ?? throw new ArgumentNullException(nameof(loginControl));
        }

        // Record logout for the current user and terminate the database session.
        public void logout(string username)
        {
            Account account = loginControl.CurrentAccount;
            if (account == null)
                throw new InvalidOperationException("No user is currently logged in.");

            if (!string.Equals(account.GetUsername(), username,
                StringComparison.Ordinal))
                throw new UnauthorizedAccessException(
                    "The logout username does not match the active session.");

            // Revoke the credential before recording the logout event.
            endSession();

            if (!DBConnector.saveLogout(username))
                throw new InvalidOperationException("Unable to record the user's logout.");
        }

        // Clear the session only after revoking its database token.
        public void endSession()
        {
            string token = loginControl.GetCurrentSessionToken();
            if (!string.IsNullOrWhiteSpace(token) &&
                !DBConnector.RevokeSession(token))
            {
                throw new InvalidOperationException(
                    "Unable to revoke the user's database session.");
            }

            loginControl.ClearSession();
        }
    }
}