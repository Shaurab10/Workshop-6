using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        List<TourBooking> bookings = new List<TourBooking>
        {
            new TourBooking { CustomerName = "Ram", Destination = "Kathmandu", Price = 8000,  DurationInDay = 3, IsInternational = false },
            new TourBooking { CustomerName = "Sita", Destination = "Bangkok",   Price = 15000, DurationInDay = 5, IsInternational = true },
            new TourBooking { CustomerName = "Hari", Destination = "Pokhara",   Price = 12000, DurationInDay = 5, IsInternational = false },
            new TourBooking { CustomerName = "Gita", Destination = "Dubai",     Price = 25000, DurationInDay = 7, IsInternational = true }
        };

        // Filter: price > 10000 and duration > 4 days
        var filtered = bookings
            .Where(b => b.Price > 10000 && b.DurationInDay > 4);

        // Transform (project) to TourSummary
        var projected = filtered
            .Select(b => new TourSummary
            {
                CustomerName = b.CustomerName,
                Destination = b.Destination,
                Category = b.IsInternational ? "International" : "Domestic",
                Price = b.Price
            });

        // Sort: Domestic first, then International, then by price
        var sorted = projected
            .OrderBy(t => t.Category)      // "Domestic" < "International"
            .ThenBy(t => t.Price);

        // Display in a clean format
        Console.WriteLine("Tour summary:");
        foreach (var t in sorted)
        {
            Console.WriteLine(
                $"{t.CustomerName,-10} | {t.Destination,-10} | {t.Category,-13} | Rs. {t.Price}");
        }
    }
}
