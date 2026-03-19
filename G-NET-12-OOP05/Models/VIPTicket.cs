namespace G_NET_12_OOP05.Models
{
    public class VIPTicket : Ticket
    {
        public bool Lounge { get; set; }
        public decimal Fee { get; set; }

        public VIPTicket(string movie, decimal price, bool lounge, decimal fee)
            : base(movie, price)
        {
            Lounge = lounge;
            Fee = fee;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{Id}] {MovieName} | VIP | Lounge: {(Lounge ? "Yes" : "No")} | Fee: {Fee} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new VIPTicket(MovieName, Price, Lounge, Fee);
        }
    }
}