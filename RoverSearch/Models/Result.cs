
namespace RoverSearch.Models;

public class Result
{
    public string Filename { get; set; } = string.Empty;
    public int Score { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Season { get; set; } = string.Empty;
    public string Episode { get; set; } = string.Empty;
    public string Snippet { get; set; } = string.Empty;
}
