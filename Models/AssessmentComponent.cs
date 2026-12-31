namespace GradeBook.Models;

public enum AssessmentType
{
    Coursework,
    PracticalExam,
    GroupCoursework,
    UnseenExam
}

/// <summary>One assessed part of a subject, e.g. a coursework worth 30%.</summary>
public class AssessmentComponent
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public string Name { get; set; } = "";
    public AssessmentType Type { get; set; }
    public int MaxMarks { get; set; } = 100;

    /// <summary>Share of the final mark, as a percentage.</summary>
    public int Weight { get; set; }

    public AssessmentComponent Clone() => (AssessmentComponent)MemberwiseClone();
}

public static class AssessmentTypeExtensions
{
    public static string ToLabel(this AssessmentType type) => type switch
    {
        AssessmentType.PracticalExam => "Practical exam",
        AssessmentType.GroupCoursework => "Group coursework",
        AssessmentType.UnseenExam => "Unseen exam",
        _ => "Coursework"
    };
}
