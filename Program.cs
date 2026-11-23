using ParkingGarage.Boundary;
using ParkingGarage.Control;

namespace ParkingGarage
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Preview host only. The team replaces these two callbacks during integration.
            StartupControl control = new StartupControl(
                initializeDatabase: () => { },
                openLogin: (owner, role) => MessageBox.Show(owner,
                    role + " selected.\n\nThis is the startup preview. The authentication teammate's login form connects here.",
                    "Login handoff - " + role, MessageBoxButtons.OK, MessageBoxIcon.Information));

            using (StartupForm popup = new StartupForm(control, demo: true))
                Application.Run(popup);
        }
    }
}
