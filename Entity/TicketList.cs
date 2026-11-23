
using System;
using System.Collections.Generic;

namespace ParkingGarage.Entity
{
    public class TicketList
    {
        // Private Attributes
        private readonly List<Ticket> tickets;

        // Constructor
        public TicketList()
        {
            tickets = new List<Ticket>();
        }

        // Get Tickets
        public IReadOnlyList<Ticket> GetTickets()
        {
            return tickets.AsReadOnly();
        }

        // Add Ticket
        public void Add(Ticket ticket)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket));

            tickets.Add(ticket);
        }
    }
}
