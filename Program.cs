using ParkingGarage.Boundary;
using ParkingGarage.Control;

namespace ParkingGarage
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            if (args.Contains("--self-test"))
            {
                Environment.ExitCode = StartupChecks.Run();
                return;
            }
            bool demo = args.Contains("--demo");
            using (StartupForm popup = new StartupForm(new StartupControl(), demo))
                Application.Run(popup);
        }
    }
}
