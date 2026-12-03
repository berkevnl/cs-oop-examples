using System.Reflection.Metadata.Ecma335;

namespace Library;

public class Book : LibraryItem
{
    public string Author { get; set; }
    public Book(string author, int itemId, string title) : base(itemId, title)
    {
        Author = author;
    }

    public override decimal CalculateLateFee(int daysOverdue) 
    => daysOverdue * 10;

    public void DisplayInfo()
    {
        base.DisplayInfo();
        System.Console.WriteLine($"Author: {Author}");
    }
}
