using System.Reflection;

namespace Library;

public abstract class LibraryItem
{
    // Public - Private - Protected
    protected int ItemId { get; set; }
    protected string Title { get; set; }

    // Constructor
    protected LibraryItem(int itemId, string title)
    {
        ItemId = itemId;
        Title = title;
    }

    public void DisplayInfo()
    {
        System.Console.WriteLine($"ID: {ItemId}\nTitle: {Title}");
    }

    public abstract decimal CalculateLateFee(int daysOverdue);
}
