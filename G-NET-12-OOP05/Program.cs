#region Part1 Q1
// An interface in C# is like a contract that defines a set of methods
// without implementation. Any class that implements it must provide
// its own implementation for these methods.

// We use interfaces instead of concrete classes because:

// 1- Polymorphism
// We can use the same interface with different classes.

// 2- Loose Coupling
// The code is not dependent on a specific class, so it's easier to change later.

// 3- Multiple Implementation
// A class can implement more than one interface.

// 4- Flexibility & Reusability
// Makes the system easier to extend and reuse.
#endregion


#region Part1 Q2

// a)
// The problem is that both interfaces have a method called Greet().
// The class provides only one implementation, so it's unclear
// which interface method is being used.

// b)
// The fix is to use Explicit Interface Implementation:

// class Translator : IEnglishSpeaker, IArabicSpeaker
// {
//     void IEnglishSpeaker.Greet()
//     {
//         Console.WriteLine("Hello");
//     }

//     void IArabicSpeaker.Greet()
//     {
//         Console.WriteLine("Ahlan");
//     }
// }

// This technique is called: Explicit Interface Implementation

// c)
// No, you cannot call Greet() directly like this:
// translator.Greet(); 

// You must call it using interface references:

// IEnglishSpeaker eng = new Translator();
// eng.Greet(); // Hello

// IArabicSpeaker ar = new Translator();
// ar.Greet(); // Ahlan

#endregion


#region Part1 Q3

// Shallow Copy:
// Creates a copy of the object, but reference-type fields
// are shared between the original and the copy.

// Deep Copy:
// Creates a completely independent copy, including all
// reference-type objects.

// Use Shallow Copy:
// When there are no reference types or sharing is acceptable.

// Use Deep Copy:
// When you need full independence between objects.

// Risk of Shallow Copy:
// If you modify a reference-type field (like Address),
// the change will affect both objects.

#endregion


#region Part1 Q4

// e1 and e2 are created using shallow copy

// e2.Title = "QA"
// This only changes e2

// But Dept is a reference type (shared)

// e2.Dept.Name = "Testing"
// This affects both e1 and e2

// Output:

// Dev - Testing
// QA - Testing

#endregion


#region Paert2

using G_NET_12_OOP05.Models;
using G_NET_12_OOP05.Helpers;

namespace G_NET_12_OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema();
            cinema.OpenCinema();

            var t1 = new StandardTicket("Inception", 80, "A5");
            var t2 = new VIPTicket("Avengers", 200, true, 50);
            var t3 = new IMAXTicket("Dune", 130, true);

            // Book all
            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            // Clone test
            Console.WriteLine("\n--- Clone Test ---");

            var clone = (VIPTicket)t2.Clone();
            clone.MovieName = "Interstellar";

            Console.WriteLine("Original :");
            t2.Print();

            Console.WriteLine("Clone :");
            clone.Print();

            // Cancel
            Console.WriteLine("\n--- After Cancellation ---");
            t1.Cancel();
            t1.Print();

            // Helper
            Console.WriteLine("\n--- BookingHelper.PrintAll ---");
            BookingHelper.PrintAll(cinema.GetTickets());

            cinema.CloseCinema();
        }
    }
}

#endregion