
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Drawing;
using System.Windows.Forms;
using ParkingGarage.Control;
using ParkingGarage.Entity;

namespace ParkingGarage.Boundary
{
    // Employee menu for viewing and editing
    // outstanding parking tickets.
    public sealed class EmployeeMenu : MainMenu
    {
        private readonly EditControl control;
        private readonly FlowLayoutPanel tickets;
        private readonly Label status;

        public EmployeeMenu(
            EditControl control,
            Action logout)
        {
            this.control = control ??
                throw new ArgumentNullException(nameof(control));

            ArgumentNullException.ThrowIfNull(logout);

            // ------------------------------------------
            // WINDOW CONFIGURATION
            // ------------------------------------------

            Text = "On-yeka Parking Spot - Employee";

            StartPosition = FormStartPosition.CenterParent;

            AutoScaleMode = AutoScaleMode.None;

            Font = new Font(
                "Segoe UI",
                16,
                FontStyle.Regular,
                GraphicsUnit.Pixel);

            ClientSize = new Size(720, 650);
            MinimumSize = new Size(600, 480);

            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            BackColor = Color.White;
            ForeColor = Color.FromArgb(18, 42, 72);

            // ------------------------------------------
            // MAIN LAYOUT
            // ------------------------------------------

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,

                Padding = new Padding(12),
                Margin = Padding.Empty,

                BackColor = Color.White
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 90));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 64));

            Controls.Add(layout);

            // ------------------------------------------
            // HEADER
            // ------------------------------------------

            TableLayoutPanel header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,

                ColumnCount = 2,
                RowCount = 1,

                Padding = new Padding(12, 10, 12, 10),
                Margin = Padding.Empty,

                BackColor = Color.White
            };

            header.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            header.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 120));

            header.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            // Application title
            Label heading = new Label
            {
                Text = "On-yeka Parking Spot",

                Font = new Font(
                    "Segoe UI",
                    28,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),

                Dock = DockStyle.Fill,

                AutoSize = false,
                AutoEllipsis = false,

                TextAlign = ContentAlignment.MiddleLeft,

                Padding = new Padding(0, 5, 0, 7),
                Margin = Padding.Empty,

                ForeColor = Color.FromArgb(18, 42, 72)
            };

            header.Controls.Add(heading, 0, 0);

            // ------------------------------------------
            // LOGOUT BUTTON
            // ------------------------------------------

            Button logoutButton = new Button
            {
                Text = "Logout",

                Dock = DockStyle.Fill,

                AutoSize = false,
                AutoEllipsis = false,

                TextAlign = ContentAlignment.MiddleCenter,

                Font = new Font(
                    "Segoe UI",
                    17,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                BackColor = Color.White,
                ForeColor = Color.FromArgb(18, 42, 72),

                FlatStyle = FlatStyle.Flat,

                Padding = Padding.Empty,
                Margin = new Padding(8, 6, 0, 6),

                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            logoutButton.FlatAppearance.BorderColor =
                Color.FromArgb(190, 200, 210);

            logoutButton.Click += (_, _) =>
            {
                logout();
                Close();
            };

            header.Controls.Add(logoutButton, 1, 0);
            layout.Controls.Add(header, 0, 0);

            // ------------------------------------------
            // OUTSTANDING TICKET LIST
            // ------------------------------------------

            tickets = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,

                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,

                AutoScroll = true,

                Padding = new Padding(16, 12, 16, 12),
                Margin = Padding.Empty,

                BackColor = Color.White,

                AccessibleName = "Outstanding tickets"
            };

            layout.Controls.Add(tickets, 0, 1);

            // Resize cards when the form changes size.
            tickets.Resize += (_, _) =>
                ResizeTicketCards();

            // ------------------------------------------
            // STATUS MESSAGE
            // ------------------------------------------

            status = new Label
            {
                Text = "",

                Font = new Font(
                    "Segoe UI",
                    17,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                Dock = DockStyle.Fill,

                AutoSize = false,
                AutoEllipsis = false,

                TextAlign = ContentAlignment.MiddleLeft,

                Padding = new Padding(16, 4, 8, 4),
                Margin = Padding.Empty,

                ForeColor = Color.FromArgb(18, 42, 72),

                Visible = false
            };

            layout.Controls.Add(status, 0, 2);

            // Load tickets when the menu opens.
            Shown += (_, _) => RefreshTickets();
        }

        // ------------------------------------------
        // F5 REFRESH
        // ------------------------------------------

        protected override bool ProcessCmdKey(
            ref Message message,
            Keys keyData)
        {
            if (keyData == Keys.F5)
            {
                RefreshTickets();
                return true;
            }

            return base.ProcessCmdKey(
                ref message,
                keyData);
        }

        // ------------------------------------------
        // OPEN EDIT TICKET FORM
        // ------------------------------------------

        private void EditTicket(Ticket ticket)
        {
            using EditForm form =
                new EditForm(ticket, control);

            bool saved =
                form.ShowDialog(this) == DialogResult.OK;

            RefreshTickets(saved);
        }

        // ------------------------------------------
        // LOAD OUTSTANDING TICKETS
        // ------------------------------------------

        private void RefreshTickets(bool saved = false)
        {
            tickets.SuspendLayout();

            try
            {
                // Remove previously displayed cards.
                while (tickets.Controls.Count > 0)
                {
                    System.Windows.Forms.Control oldControl =
                        tickets.Controls[0];

                    tickets.Controls.RemoveAt(0);
                    oldControl.Dispose();
                }

                // Retrieve outstanding tickets.
                IReadOnlyList<Ticket> outstanding =
                    control.GetOutstandingTickets();

                foreach (Ticket ticket in outstanding)
                {
                    AddTicketCard(ticket);
                }

                // Display status.
                if (outstanding.Count == 0)
                {
                    status.Text =
                        "No outstanding tickets.";
                }
                else if (saved)
                {
                    status.Text =
                        "Ticket price updated successfully.";
                }
                else
                {
                    status.Text = "";
                }
            }
            catch (UnauthorizedAccessException)
            {
                status.Text =
                    "Your employee session has expired. Please log in again.";

                status.ForeColor = Color.Firebrick;
            }
            catch (DbException)
            {
                status.Text = saved
                    ? "Price saved. Press F5 to reload the tickets."
                    : "Could not load tickets. Press F5 to retry.";

                status.ForeColor = Color.Firebrick;
            }
            finally
            {
                status.Visible =
                    !string.IsNullOrWhiteSpace(status.Text);

                tickets.ResumeLayout(true);

                ResizeTicketCards();
            }
        }

        // ------------------------------------------
        // CREATE TICKET CARD
        // ------------------------------------------

        private void AddTicketCard(Ticket ticket)
        {
            string exitTime =
                string.IsNullOrWhiteSpace(ticket.GetExit())
                    ? "pending"
                    : ticket.GetExit();

            string ticketInformation =
                $"Ticket {ticket.GetTicketid()}\n" +
                $"Name: {ticket.GetName()}\n" +
                $"Entry: {ticket.GetEntry()}\n" +
                $"Exit: {exitTime}\n" +
                $"Amount: {ticket.GetAmount():C2}";

            Button card = new Button
            {
                Text = ticketInformation,

                AccessibleName =
                    $"Edit ticket {ticket.GetTicketid()}",

                Width = GetTicketCardWidth(),
                Height = 170,

                AutoSize = false,
                AutoEllipsis = false,

                TextAlign = ContentAlignment.TopLeft,

                Font = new Font(
                    "Segoe UI",
                    17,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                BackColor = Color.White,
                ForeColor = Color.FromArgb(18, 42, 72),

                FlatStyle = FlatStyle.Flat,

                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(14, 12, 14, 12),

                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            card.FlatAppearance.BorderColor =
                Color.FromArgb(190, 200, 210);

            // Open EditForm when the card is selected.
            card.Click += (_, _) => EditTicket(ticket);

            tickets.Controls.Add(card);
        }

        // ------------------------------------------
        // TICKET CARD WIDTH
        // ------------------------------------------

        private int GetTicketCardWidth()
        {
            return Math.Max(
                250,
                tickets.ClientSize.Width
                    - tickets.Padding.Horizontal
                    - SystemInformation.VerticalScrollBarWidth
                    - 8);
        }

        // ------------------------------------------
        // RESIZE TICKET CARDS
        // ------------------------------------------

        private void ResizeTicketCards()
        {
            int width = GetTicketCardWidth();

            foreach (System.Windows.Forms.Control item
                in tickets.Controls)
            {
                if (item is not Button card)
                    continue;

                if (card.Width != width)
                {
                    card.Width = width;
                }

                // Measure the rendered ticket text.
                // Add space for padding and button borders.
                int textWidth = Math.Max(
                    100,
                    width - card.Padding.Horizontal - 24);

                Size measured = TextRenderer.MeasureText(
                    card.Text,
                    card.Font,
                    new Size(textWidth, 3000),
                    TextFormatFlags.WordBreak);

                int requiredHeight = Math.Max(
                    170,
                    measured.Height
                        + card.Padding.Vertical
                        + 24);

                if (card.Height != requiredHeight)
                {
                    card.Height = requiredHeight;
                }
            }
        }
    }
}
