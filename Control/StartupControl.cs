namespace ParkingGarage.Control
{
    public class StartupControl
    {
        private readonly Action initializeDatabase;
        private readonly Action<IWin32Window, string> openLogin;

        public StartupControl(Action initializeDatabase, Action<IWin32Window, string> openLogin)
        {
            this.initializeDatabase = initializeDatabase ?? throw new ArgumentNullException(nameof(initializeDatabase));
            this.openLogin = openLogin ?? throw new ArgumentNullException(nameof(openLogin));
        }

        public void startup()
        {
            initializeDatabase();
        }

        public void OpenLogin(IWin32Window owner, string selectedRole)
        {
            if (selectedRole != "Customer" && selectedRole != "Employee")
                throw new ArgumentException("Choose Customer or Employee.");
            openLogin(owner, selectedRole);
        }
    }
}
