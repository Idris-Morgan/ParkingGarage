using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ParkingGarage.Control;
using ParkingGarage.DBconnector;
using ParkingGarage.Entity;

namespace ParkingGarage.Boundary
{
    public sealed class PayForm : Form
    {
        private readonly PayControl control;
        private readonly Ticket selectedTicket;
        private readonly double hoursParked;
        private readonly ComboBox walletBox;
        private readonly TextBox phoneBox;
        private readonly Label feedbackLabel;
        private readonly Button payButton;

        // hoursParked must come from the application, not a hardcoded amount.
        public PayForm(PayControl control, Ticket selectedTicket,
            double hoursParked, string customerUsername)
        {
            this.control = control ??
                throw new ArgumentNullException(nameof(control));
            this.selectedTicket = selectedTicket ??
                throw new ArgumentNullException(nameof(selectedTicket));

            if (double.IsNaN(hoursParked) || double.IsInfinity(hoursParked) ||
                hoursParked <= 0)
                throw new ArgumentException("Invalid hours parked.", nameof(hoursParked));

            this.hoursParked = hoursParked;

            // Verify ticket ownership and outstanding status before displaying it.
            control.book(selectedTicket.GetTicketid(), customerUsername);

            Text = "On-yeka Parking Spot - Pay Ticket";
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 16, FontStyle.Regular, GraphicsUnit.Pixel);
            ClientSize = new Size(540, 480);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22),
                ColumnCount = 2,
                RowCount = 10
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            for (int i = 0; i < 7; i++)
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label heading = new Label
            {
                Text = "Customer Pay Ticket",
                Font = new Font("Segoe UI", 24, FontStyle.Bold, GraphicsUnit.Pixel),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            layout.Controls.Add(heading, 0, 0);
            layout.SetColumnSpan(heading, 2);

            // Show elapsed and billed hours separately, so the fixed
            // per-started-hour rate is transparent to the customer.
            int billableHours = DBConnector.GetBillableHours(hoursParked);
            decimal standardPrice = billableHours * DBConnector.HourlyRate;
            bool adjusted = Math.Round(selectedTicket.GetAmount(), 2) !=
                (double)standardPrice;

            AddReadOnlyRow(layout, 1, "Ticket ID:",
                selectedTicket.GetTicketid().ToString(CultureInfo.InvariantCulture));
            AddReadOnlyRow(layout, 2, "Time parked:",
                hoursParked.ToString("0.##", CultureInfo.InvariantCulture) + " hours");
            AddReadOnlyRow(layout, 3, "Billable hours:",
                billableHours.ToString(CultureInfo.InvariantCulture));
            AddReadOnlyRow(layout, 4, "Rate (started hour):",
                DBConnector.HourlyRate.ToString("C2", CultureInfo.CurrentCulture));
            AddReadOnlyRow(layout, 5, "Total due:",
                selectedTicket.GetAmount().ToString("C2", CultureInfo.CurrentCulture) +
                (adjusted ? " (adjusted)" : ""));

            layout.Controls.Add(MakeLabel("Wallet type:"), 0, 6);
            walletBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Dock = DockStyle.Fill
            };
            walletBox.Items.AddRange(new object[] { "Apple Pay", "Google Wallet" });
            walletBox.SelectedIndex = 0;
            layout.Controls.Add(walletBox, 1, 6);

            layout.Controls.Add(MakeLabel("Phone / device ID:"), 0, 7);
            phoneBox = new TextBox
            {
                Dock = DockStyle.Fill,
                MaxLength = 15,
                PlaceholderText = "10 to 15 characters"
            };
            layout.Controls.Add(phoneBox, 1, 7);

            payButton = new Button
            {
                Text = "Pay Now",
                Dock = DockStyle.Fill
            };
            payButton.Click += (_, _) => SubmitPayment();
            layout.Controls.Add(payButton, 0, 8);
            layout.SetColumnSpan(payButton, 2);
            AcceptButton = payButton;

            feedbackLabel = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.Firebrick,
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(feedbackLabel, 0, 9);
            layout.SetColumnSpan(feedbackLabel, 2);

            Controls.Add(layout);
        }

        private static Label MakeLabel(string label)
        {
            return new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private static void AddReadOnlyRow(TableLayoutPanel layout,
            int row, string label, string value)
        {
            layout.Controls.Add(MakeLabel(label), 0, row);
            layout.Controls.Add(new Label
            {
                Text = value,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 1, row);
        }

        private void SubmitPayment()
        {
            try
            {
                // A local simulation only: no external wallet or bank is contacted.
                Payment payment = new Payment(
                    selectedTicket.GetAmount(),
                    "mobilewallet",
                    walletBox.SelectedItem.ToString(),
                    phoneBox.Text.Trim(),
                    hoursParked);

                if (!control.validate(payment))
                {
                    feedbackLabel.Text =
                        "Check payment details or refresh the outstanding ticket.";
                    return;
                }

                payButton.Enabled = false;
                control.submit(payment);
                MessageBox.Show(this, control.LastReceipt,
                    "Receipt", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException)
            {
                feedbackLabel.Text = "Please check the payment information.";
            }
            catch (InvalidOperationException)
            {
                feedbackLabel.Text = "Payment could not be completed. Refresh your ticket.";
            }
            catch (UnauthorizedAccessException)
            {
                feedbackLabel.Text = "Please sign in as the ticket owner.";
            }
            catch (System.Data.SQLite.SQLiteException)
            {
                feedbackLabel.Text = "Local database unavailable. Please try again.";
            }
            finally
            {
                if (!IsDisposed)
                    payButton.Enabled = true;
            }
        }
    }
}
