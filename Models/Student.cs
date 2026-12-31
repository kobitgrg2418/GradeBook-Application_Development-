namespace GradeBook.Models;

public class Student
{
    public int Id { get; set; }

    /// <summary>The ID printed on the student's card. Must be unique.</summary>
    public string StudentNumber { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime? DateOfBirth { get; set; }
    public string ClassGroup { get; set; } = "";
    public byte[]? Photo { get; set; }

    /// <summary>Inactive students are kept so that their old results are not lost.</summary>
    public bool IsActive { get; set; } = true;

    public int ProgrammeId { get; set; }
    public int SemesterId { get; set; }

    /// <summary>Copy used by the edit form, so cancelling does not change the original.</summary>
    public Student Clone() => (Student)MemberwiseClone();
}
