using System;

namespace ParkingGarage.Entity
{
    public class Ticket
    {
        private int ticketid;
        private string name;
        private string entry;
        private string exit;
        private double amount;
        private string status;

        public Ticket(
            int ticketid,
            string name,
            string entry,
            string exit,
            double amount,
            string status)
        {
            SetTicketid(ticketid);
            SetName(name);
            SetEntry(entry);
            SetExit(exit);
            SetAmount(amount);
            SetStatus(status);
        }

        public int GetTicketid()
        {
            return ticketid;
        }

        public void SetTicketid(int ticketid)
        {
            if (ticketid < 0)
                throw new ArgumentException("Invalid ticket ID.");

            this.ticketid = ticketid;
        }

        public string GetName()
        {
            return name;
        }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
                throw new ArgumentException("Invalid customer name.");

            this.name = name.Trim();
        }

        public string GetEntry()
        {
            return entry;
        }

        public void SetEntry(string entry)
        {
            if (string.IsNullOrWhiteSpace(entry))
                throw new ArgumentException("Entry time is required.");

            this.entry = entry;
        }

        public string GetExit()
        {
            return exit;
        }

        public void SetExit(string exit)
        {
            this.exit = exit ?? "";
        }

        public double GetAmount()
        {
            return amount;
        }

        public void SetAmount(double amount)
        {
            if (double.IsNaN(amount) ||
                double.IsInfinity(amount) ||
                amount < 0)
            {
                throw new ArgumentException("Invalid ticket amount.");
            }

            this.amount = amount;
        }

        public string GetStatus()
        {
            return status;
        }

        public void SetStatus(string status)
        {
            if (status != "Paid" && status != "Not Paid")
                throw new ArgumentException("Invalid ticket status.");

            this.status = status;
        }
    }
}
