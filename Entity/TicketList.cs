using System;
using System.Collections.Generic;

namespace ParkingGarage.Entity
{
    public class TicketList
    {
        private readonly List<Ticket> tickets;

        public TicketList()
        {
            tickets = new List<Ticket>();
        }

        public IReadOnlyList<Ticket> GetTickets()
        {
            return tickets.AsReadOnly();
        }

        public void Add(Ticket ticket)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket));

            tickets.Add(ticket);
        }

        public int Count
        {
            get { return tickets.Count; }
        }

        public bool IsEmpty
        {
            get { return tickets.Count == 0; }
        }
    }
}
