using Spectre.Console;

var menuChoices = new string[3] { "View Books", "Add Book", "Delete Book" };
var books = new List<string>()
{
    "The Great Gatsby", "To Kill a Mockingbird", "1984", "Pride and Prejudice", "The Catcher in the Rye", "The Hobbit", "Moby-Dick", "War and Peace", "The Odyssey", "The Lord of the Rings", "Jane Eyre", "Animal Farm", "Brave New World", "The Chronicles of Narnia", "The Diary of a Young Girl", "The Alchemist", "Wuthering Heights", "Fahrenheit 451", "Catch-22", "The Hitchhiker's Guide to the Galaxy"
};

while (true)
{
    Console.Clear();

    var choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
        .Title("What do you want to do next?")
        .AddChoices(menuChoices));

    switch (choice)
    {
        case "View Books":
            AnsiConsole.MarkupLine("[yellow]List of Books:[/]");

            foreach (var book in books)
            {
                AnsiConsole.MarkupLine($"- [cyan]{book}[/]");
            }

            AnsiConsole.MarkupLine("Press Any Key to Continue...");
            Console.ReadKey();
            
            break;
        case "Add Book":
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

            break;
        case "Delete Book":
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

            break;
    }


}




