using System;
using System.Windows.Forms;
using ParkingGarage.Entity;

namespace ParkingGarage.Control
{
    public class Controller
    {
        // Private Attributes from the RAD class diagram
        private Form form;
        private TicketList list;
        private Ticket ticket;

        // Constructor
        public Controller()
        {
            form = null;
            list = new TicketList();
            ticket = null;
        }

        // Get the currently active form
        public Form CurrentForm
        {
            get { return form; }
        }

        // Get the current ticket list
        public TicketList CurrentTickets
        {
            get { return list; }
        }

        // Get the selected ticket
        public Ticket SelectedTicket
        {
            get { return ticket; }
        }

        // Store the currently active form
        public void SetForm(Form activeForm)
        {
            if (activeForm == null)
            {
                throw new ArgumentNullException(
                    nameof(activeForm));
            }

            form = activeForm;
        }

        // Store the tickets retrieved from DBConnector
        public void SetTickets(TicketList tickets)
        {
            if (tickets == null)
            {
                throw new ArgumentNullException(
                    nameof(tickets));
            }

            list = tickets;

            // Clear the previous selection
            ticket = null;
        }

        // Select a ticket from the current ticket list
        public void SelectTicket(int ticketId)
        {
            if (ticketId <= 0)
            {
                throw new ArgumentException(
                    "Invalid ticket ID.");
            }

            ticket = null;

            foreach (Ticket currentTicket in list.GetTickets())
            {
                if (currentTicket.GetTicketid() == ticketId)
                {
                    ticket = currentTicket;
                    return;
                }
            }

            throw new InvalidOperationException(
                "The selected ticket could not be found.");
        }

        // Clear the selected ticket
        public void ClearSelection()
        {
            ticket = null;
        }

        // Clear the current application state
        public void ClearState()
        {
            form = null;
            list = new TicketList();
            ticket = null;
        }
    }
}
