namespace GradeBook.Models;

/// <summary>A course that students enrol on, e.g. BSc (Hons) Computing.</summary>
public class Programme
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
}
