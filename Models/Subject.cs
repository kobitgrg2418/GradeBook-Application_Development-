namespace GradeBook.Models;

public class Subject
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int CreditHours { get; set; } = 3;
    public int ProgrammeId { get; set; }

    public Subject Clone() => (Subject)MemberwiseClone();
}
