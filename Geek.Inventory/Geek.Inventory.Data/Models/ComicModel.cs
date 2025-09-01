namespace Geek.Inventory.Data.Models;

public class ComicModel
{
    public int Id { get; set; }
    public int SeriesNumber { get; set; }
    public string GreekTitle { get; set; } = "";
    public string OriginalTitle { get; set; } = "";
    public int Year { get; set; }
    public int PartNumber { get; set; }
    public string Comments { get; set; } = "";
    public string Publisher { get; set; } = "";
    public string Series { get; set; } = "";
    public string Author { get; set; } = "";
    public string LanguageName { get; set; } = "";
}