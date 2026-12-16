using System.Runtime.CompilerServices;

namespace TCSA.OOP.LibraryManagementSystem;
internal class Book
{
    string Name = "Unknown";
    int Pages = 0;
    
    internal Book()
    {
        Name = "Unknown";
        Pages = 0;
        Console.WriteLine($"Book '{Name}' with {Pages} pages has been created.");
    }

    internal Book(int pages)
    {
        Name = "Unknown";
        Pages = pages;
        Console.WriteLine($"Book '{Name}' with {Pages} pages has been created.");
    }

    internal Book(string name, int pages)
    {
        Name = name;
        Pages = pages;
        Console.WriteLine($"Book '{Name}' with {Pages} pages has been created.")
    }
}
