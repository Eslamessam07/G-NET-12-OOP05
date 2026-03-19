using G_NET_12_OOP05.Interfaces;

namespace G_NET_12_OOP05.Helpers
{
    public static class BookingHelper
    {
        public static void PrintAll(IPrintable[] items)
        {
            Console.WriteLine("\n--- BookingHelper.PrintAll ---");

            foreach (var item in items)
            {
                if (item != null)
                    item.Print();
            }
        }
    }
}