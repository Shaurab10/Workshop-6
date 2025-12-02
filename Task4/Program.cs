using System;
using System.Collections.Generic;
using System.Linq;

class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

class Student
{
    public string Name { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        // 1. Selecting / Projection
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        var squared = numbers.Select(n => n * n);

        Console.WriteLine("Squared numbers:");
        foreach (var n in squared)
            Console.WriteLine(n);

        // 2. Filtering (Where) – premium books > 1000
        List<Book> books = new List<Book>
        {
            new Book { Title = "Book A", Price = 800 },
            new Book { Title = "Book B", Price = 1200 },
            new Book { Title = "Book C", Price = 2000 }
        };

        var premiumBooks = books.Where(b => b.Price > 1000);

        Console.WriteLine("\nPremium books (price > 1000):");
        foreach (var b in premiumBooks)
            Console.WriteLine($"{b.Title} - {b.Price}");

        // 3. Sorting (OrderBy) – students alphabetically
        List<Student> students = new List<Student>
        {
            new Student { Name = "Ram" },
            new Student { Name = "Asha" },
            new Student { Name = "Kiran" },
            new Student { Name = "Bina" }
        };

        var sortedStudents = students.OrderBy(s => s.Name);

        Console.WriteLine("\nStudents sorted alphabetically:");
        foreach (var s in sortedStudents)
            Console.WriteLine(s.Name);
    }
}
