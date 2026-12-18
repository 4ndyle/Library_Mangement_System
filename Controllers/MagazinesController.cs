using Spectre.Console;
using TCSA.OOP.LibraryManagementSystem.Models;
using static TCSA.OOP.LibraryManagementSystem.MockDatabase;

namespace TCSA.OOP.LibraryManagementSystem.Controllers;

internal class MagazinesController : BaseController, IBaseController
{
    public void ViewItems()
    {
        var table = new Table();

        table.AddColumn("[yellow]ID[/]");
        table.AddColumn("[yellow]Title[/]");
        table.AddColumn("[yellow]Publisher[/]");
        table.AddColumn("[yellow]Publication Date[/]");
        table.AddColumn("[yellow]Location[/]");
        table.AddColumn("[yellow]Issue Number[/]");

        // filter items in library to only magazine  types
        var libraryItems = MockDatabase.libraryItems.OfType<Magazine>().ToList();

        foreach (var magazine in libraryItems)
        {
            table.AddRow(
                magazine.Id.ToString(),
                magazine.Name,
                magazine.Publisher,
                magazine.PublishDate.ToString("yyyy-MM-dd"),
                magazine.Location,
                magazine.IssueNumber.ToString());
        }

        AnsiConsole.Write(table);

        DisplayMessage("Press Any Key to Continue...", "white");
        Console.ReadKey();
    }

    public void AddItem()
    {
        var title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the magazine to add: ");
        var publisher = AnsiConsole.Ask<string>("Enter the [green]publisher[/] of the magazine to add: ");
        var publicationDate = AnsiConsole.Ask<DateTime>("Enter the [green]publication date[/] of the magazine to add: ");
        var location = AnsiConsole.Ask<string>("Enter the [green]location[/] of the magazine to add: ");
        var issueNumber = AnsiConsole.Ask<int>("Enter the [green]issue number[/] of the magazine to add: ");

        if (libraryItems.Exists(b => b.Name.ToLower() == title.ToLower()))
        {
            DisplayMessage($"[red]The magazine '{title}' already exists in the library[/]", "red");
        }
        else
        {
            libraryItems.Add(new Magazine(libraryItems.Count + 1, title, publisher, publicationDate, location, issueNumber));
            DisplayMessage("[green]Magazine has been successfully added[/]", "green");
        }

        DisplayMessage("Press Any Key to Continue...", "white");
        Console.ReadKey();
    }

    public void DeleteItem()
    {
        var magazines = libraryItems.OfType<Magazine>().ToList();

        if (magazines.Count == 0)
        {
            DisplayMessage("[red]No magazines available to delete[/]", "red");
            return;
        }

        var magazineToDelete = AnsiConsole.Prompt<Magazine>(new SelectionPrompt<Magazine>()
            .Title("Select the title of [red]magazine[/] to delete: ")
            .UseConverter(b => $"{b.Name}")
            .AddChoices(magazines));

        if (libraryItems.Remove(magazineToDelete))
        {
            DisplayMessage($"The magazine [red]'{magazineToDelete.Name}'[/] has been deleted.", "green");
        }
        else
        {
            DisplayMessage($"[red]The magazine '{magazineToDelete.Name}' does not exist in the library[/]", "red");
        }

        DisplayMessage("Press Any Key to Continue...", "white");
        Console.ReadKey();
    }
}
