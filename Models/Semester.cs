namespace GradeBook.Models;

public class Semester
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string AcademicYear { get; set; } = "";

    public string DisplayName => $"{Name}, {AcademicYear}";
}
