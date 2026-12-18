namespace VisitorProgram.Models;

public class Visitor
{
    public int VisitorId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public int PersonsVisiting { get; set; }
    public string OwnerUnitNumber { get; set; } = string.Empty;
    public DateTime InDateTime { get; set; }
    public DateTime? OutDateTime { get; set; }
    public string Status { get; set; } = "In";
}
