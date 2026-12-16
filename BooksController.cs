using Spectre.Console;
using static TCSA.OOP.LibraryManagementSystem.MockDatabase;

namespace TCSA.OOP.LibraryManagementSystem;

internal class BooksController
{
    internal void ViewBooks()
    {
        AnsiConsole.MarkupLine("[yellow]List of Books:[/]");

        foreach (var book in books)
        {
            AnsiConsole.MarkupLine($"- [cyan]{book}[/]");
        }

        AnsiConsole.MarkupLine("Press Any Key to Continue...");
        Console.ReadKey();
    }

    internal void AddBook()
    {
        var newBook = AnsiConsole.Ask<string>("Enter the [green]title[/] of the book to add: ");

        if (books.Contains(newBook))
        {
            AnsiConsole.MarkupLine($"[red]The book '{newBook}' already exists in the library[/]");
        }
        else
        {
            books.Add(newBook);
            AnsiConsole.MarkupLine("[green]Book has been successfully added[/]");
        }

        AnsiConsole.MarkupLine("Press Any Key to Continue...");
        Console.ReadKey();
    }

    internal void DeleteBook()
    {
        if (books.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]No books available to delete[/]");
            return;
        }

        var bookToDelete = AnsiConsole.Prompt<string>(new SelectionPrompt<string>()
            .Title("Select the title of [red]book[/] to delete: ")
            .AddChoices(books));


        if (books.Remove(bookToDelete))
        {
            AnsiConsole.MarkupLine($"The book [red]'{bookToDelete}'[/] has been deleted.");
        }
        else
        {
            AnsiConsole.MarkupLine($"[red]The book '{bookToDelete}' does not exist in the library[/]");
        }

        AnsiConsole.MarkupLine("Press Any Key to Continue...");
        Console.ReadKey();
    }
}
