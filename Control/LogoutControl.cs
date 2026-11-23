
using System;
using ParkingGarage.DBconnector;
using ParkingGarage.Entity;

namespace ParkingGarage.Control
{
    public class LogoutControl
    {
        private readonly LoginControl loginControl;

        // Constructor
        public LogoutControl(LoginControl loginControl)
        {
            this.loginControl = loginControl ??
                throw new ArgumentNullException(nameof(loginControl));
        }

        // Logout the currently authenticated user
        public void logout(string username)
        {
            Account account = loginControl.CurrentAccount;

            if (account == null)
            {
                throw new InvalidOperationException(
                    "No user is currently logged in.");
            }

            if (!string.Equals(
                account.GetUsername(),
                username,
                StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException(
                    "The logout username does not match the active session.");
            }

            // Record logout date and time in SQLite
            bool saved = DBConnector.saveLogout(username);

            if (!saved)
            {
                throw new InvalidOperationException(
                    "Unable to record the user's logout.");
            }

            // End the authenticated session
            endSession();
        }

        // Clear the active session
        public void endSession()
        {
            loginControl.ClearSession();
        }
    }
}
