
using System;
using System.Windows.Forms;

namespace ParkingGarage.Control
{
    public class StartupControl
    {
        private readonly Action initializeDatabase;
        private readonly Action<IWin32Window, string> openLogin;

        // Constructor
        public StartupControl(
            Action initializeDatabase,
            Action<IWin32Window, string> openLogin)
        {
            this.initializeDatabase = initializeDatabase
                ?? throw new ArgumentNullException(
                    nameof(initializeDatabase));

            this.openLogin = openLogin
                ?? throw new ArgumentNullException(
                    nameof(openLogin));
        }

        // Initialize the application database.
        public void startup()
        {
            initializeDatabase();
        }

        // Open the login form for the selected role.
        public void OpenLogin(
            IWin32Window owner,
            string selectedRole)
        {
            if (selectedRole != "Customer" &&
                selectedRole != "Employee")
            {
                throw new ArgumentException(
                    "Invalid login role.",
                    nameof(selectedRole));
            }

            openLogin(owner, selectedRole);
        }
    }
}
