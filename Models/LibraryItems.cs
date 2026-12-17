namespace TCSA.OOP.LibraryManagementSystem.Models;

internal abstract class LibraryItems
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }

    protected LibraryItems(int id, string name, string location)
    {
        Id = id;
        Name = name;
        Location = location;
    }

    public abstract void DisplayDetails();
}
