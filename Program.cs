
using System;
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

            // Connect startup to the database and authentication.
            StartupControl control = new StartupControl(
                initializeDatabase: DBConnector.InitializeDB,
                openLogin: OpenLogin
            );

            using (StartupForm popup =
                new StartupForm(control, demo: false))
            {
                Application.Run(popup);
            }
        }

        // Open authentication form
        private static void OpenLogin(
            IWin32Window owner, string selectedRole)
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

            // Open the appropriate landing page
            // based on the authenticated account's role.
            try
            {
                if (account.GetRole() == "Customer")
                {
                    using (MainMenu menu = new MainMenu(loginControl))
                    {
                        TicketList tickets = DBConnector.getTickets(loginControl.GetCurrentSessionToken());
                        menu.display(account.GetUsername(), tickets);
                        menu.ShowDialog(owner);
                    }
                }
                
                else if (account.GetRole() == "Employee")
                {
                    // Create the ticket-editing controller using
                    // // the existing authenticated login session.
                    EditControl editControl = new EditControl(loginControl);
                    // Define the logout action.
                    Action logout = () =>
                    {
                        if (loginControl.CurrentAccount != null)
                        {
                            LogoutControl logoutControl = new LogoutControl(loginControl);
                            logoutControl.logout(loginControl.CurrentAccount.GetUsername());
                        }
                    };
                    
                    // Open the employee menu.
                    using (EmployeeMenu menu = new EmployeeMenu(editControl, logout))
                    {
                        menu.ShowDialog(owner);
                    }
                }

            }
            finally
            {
                // Record logout if the menu was closed
                // without explicitly logging out.
                if (loginControl.CurrentAccount != null)
                {
                    try
                    {
                        LogoutControl logoutControl =
                            new LogoutControl(loginControl);

                        logoutControl.logout(
                            loginControl.CurrentAccount.GetUsername());

                        MessageBox.Show(
                            "Successfully logged out.",
                            "Logout",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception)
                    {
                        loginControl.ClearSession();

                        MessageBox.Show(
                            "Session ended, but logout could not be recorded.",
                            "Logout Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
