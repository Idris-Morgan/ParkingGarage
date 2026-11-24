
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

            Theme.Configure(this, "Edit Ticket", new Size(358, 520));
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            ForeColor = Color.Black;
            Padding = new Padding(4, 16, 4, 8);

            TableLayoutPanel frame = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                BorderStyle = BorderStyle.FixedSingle
            };

            frame.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 43));

            frame.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            Controls.Add(frame);

            // Page heading
            Label heading = new()
            {
                Text = "Edit Payment",
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font(
                    "Segoe UI", 16, FontStyle.Bold)
            };

            frame.Controls.Add(heading);

            // Main form body
            TableLayoutPanel body = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                Margin = Padding.Empty,
                Padding = new Padding(6, 18, 17, 10)
            };

            foreach (int height in new[]
            {
                172, 29, 52, 29, 102, 48
            })
            {
                body.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, height));
            }

            frame.Controls.Add(body);

            // Display current ticket information
            string exitTime =
                string.IsNullOrWhiteSpace(ticket.GetExit())
                    ? "pending"
                    : ticket.GetExit();

            Label details = BoldLabel(
                $"Ticket {ticket.GetTicketid()}\n" +
                $"Name: {ticket.GetName()}\n" +
                $"Entry: {ticket.GetEntry()}\n" +
                $"Exit: {exitTime}\n" +
                $"Amount: {ticket.GetAmount():C2}");

            details.TextAlign = ContentAlignment.TopLeft;

            body.Controls.Add(details);

            // New Price
            body.Controls.Add(BoldLabel("New Price:"));

            NumberFormatInfo priceFormat =
                (NumberFormatInfo)CultureInfo
                    .CurrentCulture.NumberFormat.Clone();

            priceFormat.CurrencyGroupSizes = new[] { 0 };

            TextBox price = new()
            {
                Dock = DockStyle.Top,
                AccessibleName = "New price",
                Text = ticket.GetAmount().ToString(
                    "C", priceFormat),
                MaxLength = 32,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(12, 0, 7, 0),
                Font = new Font("Segoe UI", 15)
            };

            body.Controls.Add(price);

            // Reason for price modification
            body.Controls.Add(BoldLabel("Reason:"));

            TextBox reason = new()
            {
                Dock = DockStyle.Fill,
                AccessibleName = "Reason",
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = EditControl.MaxReasonLength,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(12, 0, 7, 10)
            };

            body.Controls.Add(reason);

            // Submit button
            FlowLayoutPanel actions = new()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };

            Button submit = new()
            {
                Text = "Submit",
                Width = 164,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 8, 0, 0)
            };

            submit.FlatAppearance.BorderColor = Color.Black;

            // Submit ticket price modification
            submit.Click += (_, _) =>
            {
                string error = control.Submit(
                    ticket,
                    price.Text,
                    reason.Text);

                if (error is not null)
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
            };

            actions.Controls.Add(submit);
            body.Controls.Add(actions);

            AcceptButton = submit;
        }

        // Close form using Escape
        protected override bool ProcessCmdKey(
            ref Message message,
            Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                return true;
            }

            return base.ProcessCmdKey(
                ref message, keyData);
        }

        // Shared bold label formatting
        private static Label BoldLabel(string text) => new()
        {
            Text = text,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Font = new Font(
                "Segoe UI", 13, FontStyle.Bold)
        };
    }
}
