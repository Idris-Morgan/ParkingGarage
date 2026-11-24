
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

            // Initialize the database and connect authentication.
            StartupControl control = new StartupControl(
                initializeDatabase: () =>
                {
                    // Create the required database tables.
                    DBConnector.InitializeDB();

#if DEBUG
                    // Create test accounts during development.
                    SeedDemoAccounts();
#endif
                },
                openLogin: OpenLogin
            );

            using (StartupForm popup =
                new StartupForm(control, demo: false))
            {
                Application.Run(popup);
            }
        }

        // Open authentication form.
        private static void OpenLogin(
            IWin32Window owner,
            string selectedRole)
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

            // Open the appropriate landing page based
            // on the authenticated account's role.
            try
            {
                if (account.GetRole() == "Customer")
                {
                    // Customer landing page.
                    using (CustomerMenu menu =
                        new CustomerMenu(loginControl))
                    {
                        menu.ShowDialog(owner);
                    }
                }
                else if (account.GetRole() == "Employee")
                {
                    // Create the ticket-editing controller.
                    EditControl editControl =
                        new EditControl(loginControl);

                    // Define the employee logout action.
                    Action logout = () =>
                    {
                        Account currentAccount =
                            loginControl.CurrentAccount;

                        if (currentAccount != null)
                        {
                            LogoutControl logoutControl =
                                new LogoutControl(loginControl);

                            logoutControl.logout(
                                currentAccount.GetUsername());
                        }
                    };

                    // Open the employee landing page.
                    using (EmployeeMenu menu =
                        new EmployeeMenu(editControl, logout))
                    {
                        menu.ShowDialog(owner);
                    }
                }
            }
            finally
            {
                // Record logout when a menu closes
                // without explicitly logging out.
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
                        // Clear local authentication if
                        // logout logging fails.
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
                                // Revocation could not be confirmed.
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

#if DEBUG
        // Create development accounts when they do not exist.
        private static void SeedDemoAccounts()
        {
            // Customer account.
            if (DBConnector.getUser("demo_customer") == null)
            {
                DBConnector.createAccount(
                    "demo_customer",
                    "Demo Customer",
                    PasswordHasher.HashPassword(
                        "Customer#2026!"),
                    "Customer"
                );
            }

            // Employee account.
            if (DBConnector.getUser("demo_employee") == null)
            {
                DBConnector.createAccount(
                    "demo_employee",
                    "Demo Employee",
                    PasswordHasher.HashPassword(
                        "Employee#2026!"),
                    "Employee"
                );
            }
        }
#endif
    }
}
