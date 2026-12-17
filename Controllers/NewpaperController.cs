using Spectre.Console;
using TCSA.OOP.LibraryManagementSystem.Models;
using static TCSA.OOP.LibraryManagementSystem.MockDatabase;

namespace TCSA.OOP.LibraryManagementSystem.Controllers;

internal class NewpaperController
{
    public void ViewItems()
    {
        var table = new Table();

        table.AddColumn("[yellow]ID[/]");
        table.AddColumn("[yellow]Title[/]");
        table.AddColumn("[yellow]Publisher[/]");
        table.AddColumn("[yellow]Publication Date[/]");
        table.AddColumn("[yellow]Location[/]");

        // filter items in library to only book types
        var libraryItems = MockDatabase.libraryItems.OfType<Newspaper>().ToList();

        foreach (var newspaper in libraryItems)
        {
            table.AddRow(
                newspaper.Id.ToString(),
                newspaper.Name,
                newspaper.Publisher,
                newspaper.PublishDate.ToString("yyyy-MM-dd"),
                newspaper.Location
            );
        }

        AnsiConsole.Write(table);

        AnsiConsole.MarkupLine("Press Any Key to Continue...");
        Console.ReadKey();
    }

    public void AddItem()
    {
        var title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the magazine to add: ");
        var publisher = AnsiConsole.Ask<string>("Enter the [green]publisher[/] of the magazine to add: ");
        var publicationDate = AnsiConsole.Ask<DateTime>("Enter the [green]publication date[/] of the magazine to add: ");
        var location = AnsiConsole.Ask<string>("Enter the [green]location[/] of the magazine to add: ");

        if (libraryItems.Exists(b => b.Name.ToLower() == title.ToLower()))
        {
            AnsiConsole.MarkupLine($"[red]The newspaper '{title}' already exists in the library[/]");
        }
        else
        {
            libraryItems.Add(new Newspaper(libraryItems.Count + 1, title, publisher, publicationDate, location));
            AnsiConsole.MarkupLine("[green]Newspaper has been successfully added[/]");
        }

        AnsiConsole.MarkupLine("Press Any Key to Continue...");
        Console.ReadKey();
    }

    public void DeleteItem()
    {
        var newspaper = libraryItems.OfType<Newspaper>().ToList();

        if (newspaper.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]No books available to delete[/]");
            return;
        }

        var newspaperToDelete = AnsiConsole.Prompt<Newspaper>(new SelectionPrompt<Newspaper>()
            .Title("Select the title of [red]newspaper[/] to delete: ")
            .UseConverter(b => $"{b.Name}")
            .AddChoices(newspaper));

        if (libraryItems.Remove(newspaperToDelete))
        {
            AnsiConsole.MarkupLine($"The newspaper [red]'{newspaperToDelete.Name}'[/] has been deleted.");
        }
        else
        {
            AnsiConsole.MarkupLine($"[red]The newspaper '{newspaperToDelete.Name}' does not exist in the library[/]");
        }

        AnsiConsole.MarkupLine("Press Any Key to Continue...");
        Console.ReadKey();
    }
}
