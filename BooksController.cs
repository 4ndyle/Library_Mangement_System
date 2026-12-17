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
            AnsiConsole.MarkupLine($"- [cyan]{book.Name}[/] - [white]{book.Pages} pages[/]");
        }

        AnsiConsole.MarkupLine("Press Any Key to Continue...");
        Console.ReadKey();
    }

    internal void AddBook()
    {
        var newBook = AnsiConsole.Ask<string>("Enter the [green]title[/] of the book to add: ");
        var newBookPages = AnsiConsole.Ask<int>("Enter the [green]number of pages[/] in the book: ");

        if (MockDatabase.books.Exists(b => b.Name.ToLower() == newBook.ToLower() && b.Pages == newBookPages))
        {
            AnsiConsole.MarkupLine($"[red]The book '{newBook}' already exists in the library[/]");
        }
        else
        {
            books.Add(new Book(newBook, newBookPages));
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

        var bookToDelete = AnsiConsole.Prompt<Book>(new SelectionPrompt<Book>()
            .Title("Select the title of [red]book[/] to delete: ")
            .UseConverter(b => $"{b.Name}")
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
