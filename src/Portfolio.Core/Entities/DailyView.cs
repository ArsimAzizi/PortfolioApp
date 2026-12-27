namespace Portfolio.Core.Entities;

public class DailyView
{
    public const string CvPath = "/cv";

    public DateOnly Day { get; set; }
    public string Path { get; set; } = "";
    public int Count { get; set; }
}
