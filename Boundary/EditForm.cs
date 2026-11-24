
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ParkingGarage.Control;
using ParkingGarage.Entity;

namespace ParkingGarage.Boundary
{
    public sealed class EditForm : Form
    {
        public EditForm(Ticket ticket, EditControl control)
        {
            ArgumentNullException.ThrowIfNull(ticket);
            ArgumentNullException.ThrowIfNull(control);

            // Window settings
            Text = "Edit Ticket";
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.None;

            Font = new Font(
                "Segoe UI", 16,
                FontStyle.Regular,
                GraphicsUnit.Pixel);

            ClientSize = new Size(620, 650);
            MinimumSize = new Size(540, 560);

            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            BackColor = Color.White;
            ForeColor = Color.FromArgb(18, 42, 72);

            // Main layout
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 7,

                Padding = new Padding(24, 18, 24, 22),
                Margin = Padding.Empty,

                BackColor = Color.White
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 64));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 175));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 34));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 62));

            Controls.Add(layout);

            // Heading
            Label heading = new Label
            {
                Text = "Edit Ticket",
                Dock = DockStyle.Fill,
                AutoSize = false,

                TextAlign = ContentAlignment.MiddleLeft,

                Font = new Font(
                    "Segoe UI", 28,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),

                ForeColor = Color.FromArgb(18, 42, 72),
                Margin = new Padding(0, 0, 0, 8)
            };

            layout.Controls.Add(heading, 0, 0);

            // Ticket information
            string exitTime =
                string.IsNullOrWhiteSpace(ticket.GetExit())
                    ? "pending"
                    : ticket.GetExit();

            Panel detailsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,

                BackColor = Color.FromArgb(247, 249, 251),
                Padding = new Padding(14, 12, 14, 12),
                Margin = new Padding(0, 0, 0, 12)
            };

            TextBox details = new TextBox
            {
                Text =
                    $"Ticket {ticket.GetTicketid()}\r\n" +
                    $"Name: {ticket.GetName()}\r\n" +
                    $"Entry: {ticket.GetEntry()}\r\n" +
                    $"Exit: {exitTime}\r\n" +
                    $"Current amount: {ticket.GetAmount():C2}",

                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                TabStop = false,

                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(247, 249, 251),
                ForeColor = Color.FromArgb(18, 42, 72),

                Font = new Font(
                    "Segoe UI", 17,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                ScrollBars = ScrollBars.Vertical
            };

            detailsPanel.Controls.Add(details);
            layout.Controls.Add(detailsPanel, 0, 1);

            // New price label
            Label priceLabel = new Label
            {
                Text = "New Price",
                Dock = DockStyle.Fill,
                AutoSize = false,

                TextAlign = ContentAlignment.MiddleLeft,

                Font = new Font(
                    "Segoe UI", 17,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),

                Margin = Padding.Empty
            };

            layout.Controls.Add(priceLabel, 0, 2);

            NumberFormatInfo priceFormat =
                (NumberFormatInfo)CultureInfo
                    .CurrentCulture.NumberFormat.Clone();

            priceFormat.CurrencyGroupSizes = new[] { 0 };

            // Price textbox
            TextBox price = new TextBox
            {
                Dock = DockStyle.Fill,
                AutoSize = false,

                AccessibleName = "New price",

                Text = ticket.GetAmount().ToString(
                    "C", priceFormat),

                MaxLength = 32,
                BorderStyle = BorderStyle.FixedSingle,

                Font = new Font(
                    "Segoe UI", 20,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                Margin = new Padding(0, 0, 0, 6)
            };

            layout.Controls.Add(price, 0, 3);

            // Reason label
            Label reasonLabel = new Label
            {
                Text = "Reason for price change",
                Dock = DockStyle.Fill,
                AutoSize = false,

                TextAlign = ContentAlignment.MiddleLeft,

                Font = new Font(
                    "Segoe UI", 17,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),

                Margin = Padding.Empty
            };

            layout.Controls.Add(reasonLabel, 0, 4);

            // Reason textbox
            TextBox reason = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,

                ScrollBars = ScrollBars.Vertical,
                AccessibleName = "Reason",

                PlaceholderText =
                    "Explain why the price is being changed...",

                MaxLength = EditControl.MaxReasonLength,
                BorderStyle = BorderStyle.FixedSingle,

                Font = new Font(
                    "Segoe UI", 17,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                Margin = new Padding(0, 0, 0, 12)
            };

            layout.Controls.Add(reason, 0, 5);

            // Action buttons
            TableLayoutPanel actions = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            actions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            actions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 132));

            actions.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 162));

            actions.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            // Cancel button
            Button cancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Dock = DockStyle.Fill,

                Font = new Font(
                    "Segoe UI", 17,
                    FontStyle.Regular,
                    GraphicsUnit.Pixel),

                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(18, 42, 72),

                Margin = new Padding(0, 6, 8, 6)
            };

            cancel.FlatAppearance.BorderColor =
                Color.FromArgb(190, 200, 210);

            // Save button
            Button submit = new Button
            {
                Text = "Save Changes",
                Dock = DockStyle.Fill,

                Font = new Font(
                    "Segoe UI", 17,
                    FontStyle.Bold,
                    GraphicsUnit.Pixel),

                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(35, 95, 175),
                ForeColor = Color.White,

                Margin = new Padding(8, 6, 0, 6),
                UseVisualStyleBackColor = false
            };

            submit.FlatAppearance.BorderSize = 0;

            // Preserve existing ticket-editing behavior
            submit.Click += (_, _) =>
            {
                string error = control.Submit(
                    ticket,
                    price.Text,
                    reason.Text);

                if (error != null)
                {
                    MessageBox.Show(
                        this,
                        error,
                        "Edit Ticket",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            };

            actions.Controls.Add(cancel, 1, 0);
            actions.Controls.Add(submit, 2, 0);

            layout.Controls.Add(actions, 0, 6);

            AcceptButton = submit;
            CancelButton = cancel;
        }
    }
}
