using Spectre.Console;
using TCSA.OOP.LibraryManagementSystem;
using static TCSA.OOP.LibraryManagementSystem.Enums;

namespace TCSA.OOP.LibraryManagementSystem;

internal class UserInterface
{
    private BooksController BooksController = new BooksController();

    internal void MainMenu()
    {
        while (true)
        {
            Console.Clear();

            var choice = AnsiConsole.Prompt(new SelectionPrompt<MenuOption>()
                .Title("What do you want to do next?")
                .AddChoices(Enum.GetValues<MenuOption>()));

            switch (choice)
            {
                case MenuOption.ViewBooks:
                    BooksController.ViewItems();
                    break;
                case MenuOption.AddBook:
                    BooksController.AddItem();
                    break;
                case MenuOption.DeleteBook:
                    BooksController.DeleteItem();
                    break;
            }
        }
    }

}
