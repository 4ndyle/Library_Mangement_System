using Spectre.Console;
using TCSA.OOP.LibraryManagementSystem.Models;
using static TCSA.OOP.LibraryManagementSystem.MockDatabase;


namespace TCSA.OOP.LibraryManagementSystem.Controllers;

internal class BooksController : BaseController, IBaseController 
{
    public void ViewItems()
    {
        var table = new Table();

        table.AddColumn("[yellow]ID[/]");
        table.AddColumn("[yellow]Title[/]");
        table.AddColumn("[yellow]Author[/]");
        table.AddColumn("[yellow]Category[/]");
        table.AddColumn("[yellow]Location[/]");
        table.AddColumn("[yellow]Pages[/]");

        // filter items in library to only book types
        var libraryItems = MockDatabase.libraryItems.OfType<Book>().ToList();

        foreach (var book in libraryItems)
        {
            table.AddRow(
                book.Id.ToString(),
                book.Name,
                book.Author,
                book.Category,
                book.Location,
                book.Pages.ToString());
        }
        
        AnsiConsole.Write(table);   

        AnsiConsole.MarkupLine("Press Any Key to Continue...");
        Console.ReadKey();
    }

    public void AddItem()
    {
        var title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the book to add: ");
        var author = AnsiConsole.Ask<string>("Enter the [green]author[/] of the book to add: ");
        var category = AnsiConsole.Ask<string>("Enter the [green]category[/] of the book to add: ");
        var location = AnsiConsole.Ask<string>("Enter the [green]location[/] of the book to add: ");
        var pages = AnsiConsole.Ask<int>("Enter the [green]number of pages[/] in the book: ");

        if (libraryItems.Exists(b => b.Name.ToLower() == title.ToLower()))
        {
            DisplayMessage("Book already exists!", "red");
        }
        else
        {
            libraryItems.Add(new Book(libraryItems.Count + 1, title, author, category, location, pages));
            DisplayMessage("Book has been successfully added!", "green");
        }

        DisplayMessage("Press Any Key to Continue...", "white");
        Console.ReadKey();
    }

    public void DeleteItem()
    {
        var books = libraryItems.OfType<Book>().ToList();

        if (books.Count == 0)
        {
            DisplayMessage("No books available to delete", "red ");
            return;
        }

        var bookToDelete = AnsiConsole.Prompt<Book>(new SelectionPrompt<Book>()
            .Title("Select the title of [red]book[/] to delete: ")
            .UseConverter(b => $"{b.Name}")
            .AddChoices(books));

        var confirmDeletion = ConfirmationDeletion(bookToDelete.Name);

        if (confirmDeletion)
        {
            if (libraryItems.Remove(bookToDelete))
            {
                DisplayMessage($"The book [red]'{bookToDelete.Name}'[/] has been deleted.", "green");
            }
            else
            {
                DisplayMessage($"[red]The book '{bookToDelete.Name}' does not exist in the library[/]", "red");
            }
        }
        else
        {
            DisplayMessage($"[yellow]Deletion of the book '{bookToDelete.Name}' has been canceled[/]", "yellow");
        }

        AnsiConsole.MarkupLine("Press Any Key to Continue...");
        Console.ReadKey();
    }
}
