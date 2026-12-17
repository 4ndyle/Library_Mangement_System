using Microsoft.Extensions.Hosting;
using Spectre.Console;
using System.Runtime.CompilerServices;

namespace TCSA.OOP.LibraryManagementSystem.Models;
internal class Book : LibraryItems
{
    internal string Author { get; set; }
    internal string Category { get; set; }
    internal int Pages { get; set; }

    internal Book(int id, string name, string author, string category, string location, int pages) : base(id, name, location)
    {
        Author = author;
        Category = category;
        Pages = pages;
    }

    public override void DisplayDetails()
    {
        var panel = new Panel(new Markup($"[bold]Book:[/] [cyan]{Name}[/] by [cyan]{Author}[/]") +
                              $"\n[bold]Pages:[/] {Pages}" +
                              $"\n[bold]Category:[/] [green]{Category}[/]" +
                              $"\n[bold]Location:[/] [blue]{Location}[/]")
        {
            Border = BoxBorder.Rounded
        };

        AnsiConsole.Write(panel);
    }
}
