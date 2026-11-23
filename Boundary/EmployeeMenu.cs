using System.Data.Common;
using ParkingGarage.Control;
using ParkingGarage.Entity;

namespace ParkingGarage.Boundary
{
    // Open this menu after authentication confirms the stored account has the Employee role.
    public sealed class EmployeeMenu : Form
    {
        private readonly EditControl control;
        private readonly TableLayoutPanel tickets;
        private readonly Label status;

        public EmployeeMenu(EditControl control, Action logout)
        {
            this.control = control ?? throw new ArgumentNullException(nameof(control));
            ArgumentNullException.ThrowIfNull(logout);
            Theme.Configure(this, "On-yeka Parking Spot - Employee", new Size(352, 464));
            BackColor = Color.White;
            ForeColor = Color.Black;

            TableLayoutPanel layout = new()
            {
                Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(6)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(layout);

            TableLayoutPanel header = new()
            {
                Dock = DockStyle.Fill, ColumnCount = 2, BorderStyle = BorderStyle.FixedSingle,
                Margin = Padding.Empty, Padding = new Padding(4, 6, 12, 6)
            };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 83));
            header.Controls.Add(new Label
            {
                Text = "On-yeka Parking Spot", Dock = DockStyle.Fill, Margin = Padding.Empty,
                TextAlign = ContentAlignment.MiddleLeft, Font = new Font(Font, FontStyle.Bold)
            });
            Button logoutButton = new() { Text = "Logout", Dock = DockStyle.Fill };
            logoutButton.Click += (_, _) =>
            {
                logout();
                Close();
            };
            header.Controls.Add(logoutButton);
            layout.Controls.Add(header);

            tickets = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, AutoScroll = true,
                Margin = new Padding(12, 7, 0, 0), AccessibleName = "Outstanding tickets"
            };
            tickets.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.Controls.Add(tickets);

            status = new Label { AutoSize = true, Dock = DockStyle.Fill, Visible = false };
            layout.Controls.Add(status);
            Shown += (_, _) => RefreshTickets();
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (keyData == Keys.F5)
            {
                RefreshTickets();
                return true;
            }

            return base.ProcessCmdKey(ref message, keyData);
        }

        private void EditTicket(Ticket ticket)
        {
            using EditForm form = new(ticket, control);
            bool saved = form.ShowDialog(this) == DialogResult.OK;
            RefreshTickets(saved);
        }

        private void RefreshTickets(bool saved = false)
        {
            tickets.SuspendLayout();
            try
            {
                while (tickets.Controls.Count > 0)
                    tickets.Controls[0].Dispose();

                tickets.RowStyles.Clear();
                tickets.RowCount = 0;
                IReadOnlyList<Ticket> outstanding = control.GetOutstandingTickets();
                foreach (Ticket ticket in outstanding)
                {
                    Button card = new()
                    {
                        Text = $"Ticket {ticket.Id}:\r\nName: {ticket.CustomerName}\r\nEntry: {ticket.Entry}\r\nExit: {ticket.Exit ?? "pending"}\r\nAmount: {ticket.Amount:C}",
                        AccessibleName = $"Edit ticket {ticket.Id}", TextAlign = ContentAlignment.TopLeft,
                        Dock = DockStyle.Top, Height = 114, FlatStyle = FlatStyle.Flat, BackColor = Color.White,
                        Margin = new Padding(0, 0, 3, 8), Padding = new Padding(4, 2, 4, 2)
                    };
                    card.FlatAppearance.BorderColor = Color.Black;
                    card.Click += (_, _) => EditTicket(ticket);
                    int row = tickets.RowCount++;
                    tickets.RowStyles.Add(new RowStyle(SizeType.Absolute, 122));
                    tickets.Controls.Add(card, 0, row);
                }

                status.Text = outstanding.Count == 0 ? "No outstanding tickets." : string.Empty;
            }
            catch (DbException)
            {
                status.Text = saved ? "Price saved. Press F5 to reload the tickets."
                    : "Could not load tickets. Press F5 to retry.";
            }
            finally
            {
                status.Visible = status.Text.Length > 0;
                tickets.ResumeLayout();
            }
        }
    }
}
