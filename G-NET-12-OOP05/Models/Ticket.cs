using G_NET_12_OOP05.Interfaces;

namespace G_NET_12_OOP05.Models
{
    public abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        private static int counter = 0;

        public int Id { get; }
        public string MovieName { get; set; }
        public decimal Price { get; set; }

        public bool IsBooked { get; private set; }

        public Ticket(string movie, decimal price)
        {
            Id = ++counter;
            MovieName = movie;
            Price = price;
        }

        public decimal PriceAfterTax => Price * 1.14m;

        public void Book()
        {
            if (!IsBooked)
                IsBooked = true;
        }

        public void Cancel()
        {
            if (IsBooked)
                IsBooked = false;
        }

        public abstract void Print();
        public abstract object Clone();
    }
}