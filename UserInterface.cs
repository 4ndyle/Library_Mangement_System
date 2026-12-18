using Spectre.Console;
using TCSA.OOP.LibraryManagementSystem.Controllers;
using static TCSA.OOP.LibraryManagementSystem.Enums;

namespace TCSA.OOP.LibraryManagementSystem;

internal class UserInterface
{
    private BooksController _booksController = new BooksController();
    private MagazinesController _magazinesController = new MagazinesController();
    private NewspapersController _newspapersController  = new NewspapersController();

    internal void MainMenu()
    {
        while (true)
        {
            Console.Clear();

            var libraryItemType = AnsiConsole.Prompt(new SelectionPrompt<ItemType>()
                .Title("Select the type of library items you want to manage:")
                .AddChoices(Enum.GetValues<ItemType>()));

            var choice = AnsiConsole.Prompt(new SelectionPrompt<MenuOption>()
                .Title("What do you want to do next?")
                .AddChoices(Enum.GetValues<MenuOption>()));

            switch (choice)
            {
                case MenuOption.ViewItem:
                    ViewItems(libraryItemType);
                    break;
                case MenuOption.AddItem:
                    AddItem(libraryItemType);
                    break;
                case MenuOption.DeleteItem:
                    DeleteItem(libraryItemType);
                    break;
            }
        }
    }

    private void ViewItems(ItemType itemType) 
    {
        switch(itemType)
        {
            case ItemType.Book:
                _booksController.ViewItems();
                break;
            
            case ItemType.Magazine:
                _magazinesController.ViewItems();
                break;
            case ItemType.Newspaper:
                _newspapersController.ViewItems();
                break;
        }
    }

    private void AddItem(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.Book:
                _booksController.AddItem();
                break;
            case ItemType.Magazine:
                _magazinesController.AddItem();
                break;
            case ItemType.Newspaper:
                _newspapersController.AddItem();
                break;  
        }
    }

    private void DeleteItem(ItemType itemType)
    {
        switch(itemType)
        {
            case ItemType.Book:
                _booksController.DeleteItem();
                break;
            case ItemType.Magazine:
                _magazinesController.DeleteItem();
                break;
            case ItemType.Newspaper:
                _newspapersController.DeleteItem();
                break;  
        }
    }
}
