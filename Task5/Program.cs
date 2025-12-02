using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // 1. Aggregation Operator
        List<CashierSales> cashierSales = new List<CashierSales>
        {
            new CashierSales { CashierName = "A", SalesAmount = 5000 },
            new CashierSales { CashierName = "B", SalesAmount = 8000 },
            new CashierSales { CashierName = "C", SalesAmount = 3000 }
        };

        int totalCashiers = cashierSales.Count();
        double totalSales = cashierSales.Sum(c => c.SalesAmount);
        double maxSales = cashierSales.Max(c => c.SalesAmount);
        double minSales = cashierSales.Min(c => c.SalesAmount);
        double avgSales = cashierSales.Average(c => c.SalesAmount);

        Console.WriteLine("Total cashiers: " + totalCashiers);
        Console.WriteLine("Total sales: " + totalSales);
        Console.WriteLine("Highest sales: " + maxSales);
        Console.WriteLine("Lowest sales: " + minSales);
        Console.WriteLine("Average sales: " + avgSales);

        // 2. Quantifier Operators (Any/All)
        List<Applicant> applicants = new List<Applicant>
        {
            new Applicant { Name = "Ram", Age = 17 },
            new Applicant { Name = "Sita", Age = 19 },
            new Applicant { Name = "Hari", Age = 20 }
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age > 16);

        Console.WriteLine("\nAny applicant under 18: " + anyUnder18);
        Console.WriteLine("All applicants above 16: " + allAbove16);

        // 3. Element Operators (First, Last, FirstOrDefault)
        List<Music> songs = new List<Music>
        {
            new Music { Title = "Song1", DurationSeconds = 180 },
            new Music { Title = "Song2", DurationSeconds = 260 },
            new Music { Title = "Song3", DurationSeconds = 500 }
        };

        var firstSong = songs.First();
        var lastSong = songs.Last();
        var firstAbove4Min = songs.First(s => s.DurationSeconds > 240); // > 4 min
        var firstAbove10Min = songs.FirstOrDefault(s => s.DurationSeconds > 600); // > 10 min

        Console.WriteLine("\nFirst song: " + firstSong.Title);
        Console.WriteLine("Last song: " + lastSong.Title);
        Console.WriteLine("First song > 4 min: " + firstAbove4Min.Title);
        Console.WriteLine("First song > 10 min: " +
            (firstAbove10Min == null ? "None" : firstAbove10Min.Title));
    }
}
