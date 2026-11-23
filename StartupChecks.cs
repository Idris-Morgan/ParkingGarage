using ParkingGarage.Boundary;
using ParkingGarage.Control;
using ParkingGarage.DBconnector;
using System.Data.SQLite;

namespace ParkingGarage
{
    internal static class StartupChecks
    {
        private static void Require(bool ok, string label)
        { if (!ok) throw new Exception("FAILED: " + label); }

        internal static int Run()
        {
            string root = Environment.GetEnvironmentVariable("PARKINGGARAGE_TEST_OUTPUT") ??
                Path.Combine(Path.GetTempPath(), "ParkingGarageCheck-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            Environment.SetEnvironmentVariable("PARKINGGARAGE_DATA_DIR", Path.Combine(root, "database"));
            try
            {
                StartupControl startup = new StartupControl();
                startup.startup(); startup.startup();
                Require(File.Exists(Path.Combine(root, "database", "garage.db")), "Database initialized; repeat startup is safe");
                Require(DBConnector.getUser(DemoData.CustomerName) == null, "Normal startup does not seed accounts");
                DemoData.Ensure(); DemoData.Ensure();
                LoginControl login = new LoginControl();
                Require(!login.login("not-a-real-user", "wrong"), "Unknown username rejected");
                Require(!login.login(DemoData.CustomerName, "wrong"), "Wrong password rejected");
                Require(login.login(DemoData.CustomerName, DemoData.Password), "Customer login succeeds");
                Require(login.CurrentAccount.GetRole() == "Customer", "Stored customer role retained");
                Require(DBConnector.getTickets(DemoData.CustomerName).GetTickets().Count == 1, "Tickets returned as entity collection");
                Require(DBConnector.saveLogout(DemoData.CustomerName), "Customer logout saved");
                Require(login.login(DemoData.EmployeeName, DemoData.Password), "Employee login succeeds");
                Require(login.CurrentAccount.GetRole() == "Employee", "Stored employee role retained");
                Require(DBConnector.saveLogout(DemoData.EmployeeName), "Employee logout saved");
                using (SQLiteConnection c = new SQLiteConnection("Data Source=" + Path.Combine(root, "database", "garage.db")))
                {
                    c.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand("SELECT COUNT(*) FROM SESSIONLOGLOGIN", c))
                        Require(Convert.ToInt32(cmd.ExecuteScalar()) == 4, "All login attempts recorded");
                    using (SQLiteCommand cmd = new SQLiteCommand("SELECT COUNT(*) FROM SESSIONLOGLOGOUT", c))
                        Require(Convert.ToInt32(cmd.ExecuteScalar()) == 2, "Both logout events recorded");
                }
                using (StartupForm form = new StartupForm(startup, initializeOnShow: false))
                {
                    Require(!form.CustomerButton.Enabled && !form.EmployeeButton.Enabled, "Selection disabled before initialization");
                    form.CreateControl();
                    Task initialization = form.InitializeAsync();
                    while (!initialization.IsCompleted) Application.DoEvents();
                    initialization.GetAwaiter().GetResult();
                    Require(form.Ready && form.CustomerButton.Enabled && form.EmployeeButton.Enabled, "Startup enables both role buttons");
                    Render(form, Path.Combine(root, "startup.png"));
                    CheckNavigation(form, form.CustomerButton, "Customer");
                    CheckNavigation(form, form.EmployeeButton, "Employee");
                }
                using (LoginForm form = new LoginForm("Customer"))
                { Require(form.SelectedRole == "Customer", "Customer login handoff"); Render(form, Path.Combine(root, "login.png")); }
                using (LoginForm form = new LoginForm("Employee"))
                    Require(form.SelectedRole == "Employee", "Employee login handoff");
                using (StartupForm form = new StartupForm(new FailingStartupControl(), initializeOnShow: false))
                {
                    Task initialization = form.InitializeAsync();
                    while (!initialization.IsCompleted) Application.DoEvents();
                    initialization.GetAwaiter().GetResult();
                    Require(!form.Ready && !form.CustomerButton.Enabled && !form.EmployeeButton.Enabled,
                        "Initialization failure prevents login navigation");
                    Render(form, Path.Combine(root, "startup-error.png"));
                }
                File.WriteAllText(Path.Combine(root, "test-result.txt"), "PASS: startup, database initialization, no default accounts, demo setup, customer/employee login, invalid login, ticket entities, login/logout records, both role-button modal navigation/back paths, and startup failure state.\nUI previews were rendered directly from the Windows Forms controls. Manual click-through remains recommended.\n");
                return 0;
            }
            catch (Exception ex)
            { File.WriteAllText(Path.Combine(root, "test-result.txt"), ex.ToString()); return 1; }
        }

        private static void Render(Form form, string path)
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-30000, -30000);
            form.ShowInTaskbar = false;
            form.Show(); Application.DoEvents(); form.PerformLayout();
            using (Bitmap image = new Bitmap(form.Width, form.Height))
            {
                using (Graphics graphics = form.CreateGraphics()) image.SetResolution(graphics.DpiX, graphics.DpiY);
                form.DrawToBitmap(image, new Rectangle(Point.Empty, form.Size)); image.Save(path);
            }
        }

        private static void CheckNavigation(StartupForm parent, Button button, string expectedRole)
        {
            bool found = false;
            using (System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 20 })
            {
                timer.Tick += (_, _) =>
                {
                    foreach (LoginForm form in Application.OpenForms.OfType<LoginForm>().ToArray())
                    { found = form.SelectedRole == expectedRole; form.Close(); }
                };
                timer.Start(); button.PerformClick(); timer.Stop();
            }
            Require(found && parent.Visible, expectedRole + " button opens login and Back returns to selection");
        }

        private sealed class FailingStartupControl : StartupControl
        { public override void startup() { throw new IOException("Simulated unavailable database."); } }
    }
}
