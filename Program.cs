using System;
using System.Globalization;
using System.Windows.Forms;
using ParkingGarage.Boundary;
using ParkingGarage.Control;
using ParkingGarage.DBconnector;
using ParkingGarage.Entity;

namespace ParkingGarage
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            StartupControl control = new StartupControl(
                initializeDatabase: () =>
                {
                    DBConnector.InitializeDB();

#if DEBUG
                    // Populate a new development database once.
                    SeedDemoAccounts();
                    DBConnector.SeedDemoTickets();
#endif
                },
                openLogin: OpenLogin);

            using (StartupForm popup = new StartupForm(control, demo: false))
            {
                Application.Run(popup);
            }
        }

        private static void OpenLogin(IWin32Window owner, string selectedRole)
        {
            LoginControl loginControl = new LoginControl();

            using (LoginForm loginForm = new LoginForm(
                loginControl,
                selectedRole,
                account => { }))
            {
                if (loginForm.ShowDialog(owner) != DialogResult.OK)
                    return;
            }

            Account account = loginControl.CurrentAccount;
            if (account == null)
                return;

            try
            {
                // A successful password check must not silently open
                // the opposite role's menu from the selected login screen.
                if (!string.Equals(
                    account.GetRole(), selectedRole, StringComparison.Ordinal))
                {
                    MessageBox.Show(
                        owner,
                        "This account has the " + account.GetRole() +
                        " role. Please choose the matching sign-in option.",
                        "Incorrect Account Type",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                if (account.GetRole() == "Customer")
                {
                    using (CustomerMenu menu = new CustomerMenu(loginControl))
                    {
                        // Connect the existing customer Pay button to PayForm.
                        menu.PayTicketRequested += ticketId =>
                            OpenPayment(menu, loginControl, ticketId);

                        menu.ShowDialog(owner);
                    }
                }
                else if (account.GetRole() == "Employee")
                {
                    EditControl editControl = new EditControl(loginControl);

                    Action logout = () =>
                    {
                        Account currentAccount = loginControl.CurrentAccount;
                        if (currentAccount != null)
                        {
                            LogoutControl logoutControl =
                                new LogoutControl(loginControl);
                            logoutControl.logout(currentAccount.GetUsername());
                        }
                    };

                    using (EmployeeMenu menu =
                        new EmployeeMenu(editControl, logout))
                    {
                        menu.ShowDialog(owner);
                    }
                }
            }
            finally
            {
                // Closing a menu with X also ends the database session.
                // Explicit LogoutControl.logout() clears CurrentAccount,
                // so it does not get recorded twice.
                if (loginControl.CurrentAccount != null)
                {
                    try
                    {
                        LogoutControl logoutControl =
                            new LogoutControl(loginControl);
                        logoutControl.logout(
                            loginControl.CurrentAccount.GetUsername());
                    }
                    catch (Exception)
                    {
                        string sessionToken =
                            loginControl.GetCurrentSessionToken();

                        if (!string.IsNullOrWhiteSpace(sessionToken))
                        {
                            try
                            {
                                DBConnector.RevokeSession(sessionToken);
                            }
                            catch (Exception)
                            {
                                // Database revocation could not be confirmed.
                            }
                        }

                        loginControl.ClearSession();
                        MessageBox.Show(
                            "Session ended locally, but logout " +
                            "could not be fully recorded or revoked.",
                            "Logout Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Called only by CustomerMenu.PayTicketRequested.
        private static void OpenPayment(
            CustomerMenu menu,
            LoginControl loginControl,
            int ticketId)
        {
            try
            {
                if (!loginControl.HasActiveSession("Customer"))
                    throw new UnauthorizedAccessException(
                        "Please log in again before paying a ticket.");

                // Re-read the ticket through the authenticated session.
                // The DB connector enforces ticket ownership.
                Ticket ticket = DBConnector.getTicket(
                    ticketId,
                    loginControl.GetCurrentSessionToken());

                if (ticket == null)
                    throw new InvalidOperationException(
                        "The selected ticket could not be found.");

                if (string.Equals(
                    ticket.GetStatus(), "Paid", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        "This ticket has already been paid.");

                // Use actual ticket timestamps, not a fixed demo duration.
                if (!DateTime.TryParse(
                    ticket.GetEntry(),
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces,
                    out DateTime entry))
                {
                    throw new InvalidOperationException(
                        "The ticket's entry time is not valid.");
                }

                DateTime exit;
                if (string.IsNullOrWhiteSpace(ticket.GetExit()))
                {
                    // An open ticket is measured up to the current time.
                    exit = DateTime.Now;
                }
                else if (!DateTime.TryParse(
                    ticket.GetExit(),
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces,
                    out exit))
                {
                    throw new InvalidOperationException(
                        "The ticket's exit time is not valid.");
                }

                double hoursParked = (exit - entry).TotalHours;
                if (hoursParked <= 0)
                    throw new InvalidOperationException(
                        "The ticket's exit time must be after its entry time.");

                PayControl payControl = new PayControl(loginControl);
                using (PayForm payForm = new PayForm(
                    payControl,
                    ticket,
                    hoursParked,
                    loginControl.CurrentAccount.GetUsername()))
                {
                    if (payForm.ShowDialog(menu) == DialogResult.OK)
                    {
                        // Show the updated Paid status immediately.
                        menu.LoadTickets();
                    }
                }
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is InvalidOperationException ||
                ex is UnauthorizedAccessException ||
                ex is System.Data.SQLite.SQLiteException)
            {
                MessageBox.Show(
                    menu,
                    ex.Message,
                    "Payment Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

#if DEBUG
        private static void SeedDemoAccounts()
        {
            if (DBConnector.getUser("demo_customer") == null)
            {
                DBConnector.createAccount(
                    "demo_customer",
                    "Demo Customer",
                    PasswordHasher.HashPassword("Customer#2026!"),
                    "Customer");
            }

            if (DBConnector.getUser("demo_employee") == null)
            {
                DBConnector.createAccount(
                    "demo_employee",
                    "Demo Employee",
                    PasswordHasher.HashPassword("Employee#2026!"),
                    "Employee");
            }
        }
#endif
    }
}
