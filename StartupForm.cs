using ParkingGarage.Control;

namespace ParkingGarage.Boundary
{
    public sealed class StartupForm : Form
    {
        private readonly StartupControl control;
        private readonly bool demo;
        internal Button CustomerButton { get; }
        internal Button EmployeeButton { get; }
        internal Label StatusLabel { get; }
        internal bool Ready { get; private set; }

        public StartupForm(StartupControl control, bool demo = false, bool initializeOnShow = true)
        {
            this.control = control; this.demo = demo;
            Theme.Configure(this, "On-yeka Parking Spot", new Size(680, 620));
            TableLayoutPanel page = new TableLayoutPanel { Dock = DockStyle.Fill,
                Padding = new Padding(36, 22, 36, 22), ColumnCount = 1, RowCount = 9 };
            foreach (int height in new[] { 27, 55, 40, 175, 53, 95, 32, 50, 24 })
                page.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            Controls.Add(page);
            Label tag = Theme.Text("ON-YEKA  /  PARKING GARAGE", 9, true);
            tag.ForeColor = Theme.Muted; page.Controls.Add(tag);
            page.Controls.Add(Theme.Text("On-yeka Parking Spot", 23, true));
            Label intro = Theme.Text("Welcome to On-yeka Parking Spot.", 11);
            intro.ForeColor = Theme.Muted; page.Controls.Add(intro);
            page.Controls.Add(new GarageArt { Dock = DockStyle.Fill, Margin = Padding.Empty });
            page.Controls.Add(Theme.Text("Choose how you want to sign in", 13, true));
            TableLayoutPanel choices = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = Padding.Empty };
            choices.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            choices.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            CustomerButton = Theme.Button("Customer\nTickets & payments", true);
            CustomerButton.AccessibleName = "Customer"; CustomerButton.Margin = new Padding(0, 0, 7, 6);
            EmployeeButton = Theme.Button("Employee\nTicket management");
            EmployeeButton.AccessibleName = "Employee"; EmployeeButton.Margin = new Padding(7, 0, 0, 6);
            CustomerButton.Enabled = EmployeeButton.Enabled = false;
            CustomerButton.Click += (_, _) => OpenRole("Customer");
            EmployeeButton.Click += (_, _) => OpenRole("Employee");
            choices.Controls.Add(CustomerButton); choices.Controls.Add(EmployeeButton); page.Controls.Add(choices);
            StatusLabel = Theme.Text("Preparing the local database...", 9); StatusLabel.ForeColor = Theme.Muted;
            page.Controls.Add(StatusLabel);
            Button exit = Theme.Button("Close"); exit.Width = 90; exit.Dock = DockStyle.Right;
            exit.Click += (_, _) => Close(); page.Controls.Add(exit); CancelButton = exit;
            Label foot = Theme.Text(demo ? "Startup preview | Database and login connect during team integration" : "Desktop application | Local garage records", 8);
            foot.ForeColor = Theme.Muted; page.Controls.Add(foot);
            if (initializeOnShow) Shown += async (_, _) => await InitializeAsync();
        }

        internal async Task InitializeAsync()
        {
            try
            {
                await Task.Run(() => { control.startup(); });
                Ready = true; CustomerButton.Enabled = EmployeeButton.Enabled = true;
                StatusLabel.Text = demo ? "Preview ready - database and login are not connected" : "Ready to sign in"; StatusLabel.ForeColor = Theme.Accent;
                CustomerButton.Focus();
            }
            catch (Exception)
            {
                Ready = false; CustomerButton.Enabled = EmployeeButton.Enabled = false;
                StatusLabel.Text = "Could not prepare the database. Close and try again, or contact your team.";
                StatusLabel.ForeColor = Color.Firebrick;
            }
        }

        private void OpenRole(string role)
        {
            if (!Ready) return;
            Hide();
            try { control.OpenLogin(this, role); }
            finally { Show(); Activate(); }
        }
    }
}
