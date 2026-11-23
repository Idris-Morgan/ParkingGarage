
using System;

namespace ParkingGarage.Entity
{
    public class Ticket
    {
        // Private Attributes
        private int ticketid;
        private string name;
        private string entry;
        private string exit;
        private double amount;
        private string status;

        // Constructor
        public Ticket(int ticketid, string name, string entry,
                      string exit, double amount, string status)
        {
            this.ticketid = ticketid;
            this.name = name;
            this.entry = entry;
            this.exit = exit;
            this.amount = amount;
            this.status = status;
        }

        // Ticket ID
        public int GetTicketid()
        {
            return ticketid;
        }

        public void SetTicketid(int ticketid)
        {
            this.ticketid = ticketid;
        }

        // Name
        public string GetName()
        {
            return name;
        }

        public void SetName(string name)
        {
            this.name = name;
        }

        // Entry
        public string GetEntry()
        {
            return entry;
        }

        public void SetEntry(string entry)
        {
            this.entry = entry;
        }

        // Exit
        public string GetExit()
        {
            return exit;
        }

        public void SetExit(string exit)
        {
            this.exit = exit;
        }

        // Amount
        public double GetAmount()
        {
            return amount;
        }

        public void SetAmount(double amount)
        {
            this.amount = amount;
        }

        // Status
        public string GetStatus()
        {
            return status;
        }

        public void SetStatus(string status)
        {
            this.status = status;
        }
    }
}
