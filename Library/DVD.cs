namespace Library;

public class DVD : LibraryItem
{
    public double Duration { get; set; }

    public DVD(double duration, int itemId, string title) : base(itemId, title)
    {
        Duration = duration;
    }

    public void DisplayInfo()
    {
        base.DisplayInfo();
        System.Console.WriteLine($"Duration: {Duration}");
    }

    public override decimal CalculateLateFee(int daysOverdue)
    {
        return 10 * daysOverdue + 5;
    }
}
