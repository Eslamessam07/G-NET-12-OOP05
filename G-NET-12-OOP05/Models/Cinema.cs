using G_NET_12_OOP05.Interfaces;

namespace G_NET_12_OOP05.Models
{
    public class Cinema
    {
        private IPrintable[] tickets = new IPrintable[20];
        private int count = 0;

        public void OpenCinema()
        {
            Console.WriteLine("=== Cinema Opened ===");
        }

        public void CloseCinema()
        {
            Console.WriteLine("=== Cinema Closed ===");
        }

        public void AddTicket(IPrintable t)
        {
            if (count < 20)
                tickets[count++] = t;
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("\n--- All Tickets ---");

            for (int i = 0; i < count; i++)
                tickets[i].Print();
        }

        public IPrintable[] GetTickets()
        {
            IPrintable[] result = new IPrintable[count];

            for (int i = 0; i < count; i++)
                result[i] = tickets[i];

            return result;
        }
    }
}