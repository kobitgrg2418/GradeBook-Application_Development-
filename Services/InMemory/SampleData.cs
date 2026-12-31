using GradeBook.Models;

namespace GradeBook.Services.InMemory;

/// <summary>Made-up records for trying out the UI. None of these are real students.</summary>
public static class SampleData
{
    public static readonly List<Programme> Programmes =
    [
        new() { Id = 1, Code = "BSC-CP", Name = "BSc (Hons) Computing" },
        new() { Id = 2, Code = "BBA", Name = "BA (Hons) Business Administration" },
        new() { Id = 3, Code = "BSC-NW", Name = "BSc (Hons) Networking" }
    ];

    public static readonly List<Semester> Semesters =
    [
        new() { Id = 1, Name = "Semester 1", AcademicYear = "2026/27" },
        new() { Id = 2, Name = "Semester 2", AcademicYear = "2026/27" }
    ];

    public static List<Student> CreateStudents() =>
    [
        NewStudent(1, "24010001", "Aarati Shrestha", "aarati.shrestha@example.com", programmeId: 1, semesterId: 1, group: "C1"),
        NewStudent(2, "24010038", "Bibek Tamang", "bibek.tamang@example.com", programmeId: 1, semesterId: 1, group: "C2"),
        NewStudent(3, "24010075", "Deepa Gurung", "deepa.gurung@example.com", programmeId: 2, semesterId: 1, group: "B1"),
        NewStudent(4, "24010112", "Ishan Maharjan", "ishan.maharjan@example.com", programmeId: 1, semesterId: 2, group: "C1"),
        NewStudent(5, "24010149", "Kritika Rai", "kritika.rai@example.com", programmeId: 3, semesterId: 1, group: "N1"),
        NewStudent(6, "24010186", "Milan Thapa", "milan.thapa@example.com", programmeId: 2, semesterId: 2, group: "B1"),
        NewStudent(7, "24010223", "Nisha Adhikari", "nisha.adhikari@example.com", programmeId: 1, semesterId: 1, group: "C2"),
        NewStudent(8, "24010260", "Prakash Limbu", "prakash.limbu@example.com", programmeId: 1, semesterId: 2, group: "C1", isActive: false),
        NewStudent(9, "24010297", "Reema Karki", "reema.karki@example.com", programmeId: 3, semesterId: 2, group: "N1"),
        NewStudent(10, "24010334", "Roshan Basnet", "roshan.basnet@example.com", programmeId: 1, semesterId: 1, group: "C1"),
        NewStudent(11, "24010371", "Sabina Lama", "sabina.lama@example.com", programmeId: 2, semesterId: 1, group: "B1"),
        NewStudent(12, "24010408", "Suraj Poudel", "suraj.poudel@example.com", programmeId: 1, semesterId: 2, group: "C2"),
        NewStudent(13, "24010445", "Tenzin Sherpa", "tenzin.sherpa@example.com", programmeId: 1, semesterId: 1, group: "C2"),
        NewStudent(14, "24010482", "Yamuna Bhattarai", "yamuna.bhattarai@example.com", programmeId: 3, semesterId: 2, group: "N1")
    ];

    public static List<Subject> CreateSubjects() =>
    [
        new() { Id = 1, Code = "CP101", Name = "Programming Fundamentals", CreditHours = 4, ProgrammeId = 1 },
        new() { Id = 2, Code = "CP102", Name = "Database Systems", CreditHours = 3, ProgrammeId = 1 },
        new() { Id = 3, Code = "CP201", Name = "Software Engineering", CreditHours = 3, ProgrammeId = 1 },
        new() { Id = 4, Code = "BA101", Name = "Principles of Management", CreditHours = 3, ProgrammeId = 2 },
        new() { Id = 5, Code = "BA102", Name = "Business Accounting", CreditHours = 3, ProgrammeId = 2 },
        new() { Id = 6, Code = "NW101", Name = "Computer Networks", CreditHours = 4, ProgrammeId = 3 },
        new() { Id = 7, Code = "NW102", Name = "Network Security", CreditHours = 3, ProgrammeId = 3 }
    ];

    public static List<AssessmentComponent> CreateComponents() =>
    [
        new() { Id = 1, SubjectId = 1, Name = "Coursework 1", Type = AssessmentType.Coursework, MaxMarks = 100, Weight = 30 },
        new() { Id = 2, SubjectId = 1, Name = "Lab exam", Type = AssessmentType.PracticalExam, MaxMarks = 50, Weight = 20 },
        new() { Id = 3, SubjectId = 1, Name = "Final exam", Type = AssessmentType.UnseenExam, MaxMarks = 100, Weight = 50 },
        new() { Id = 4, SubjectId = 2, Name = "Database design report", Type = AssessmentType.GroupCoursework, MaxMarks = 100, Weight = 40 },
        new() { Id = 5, SubjectId = 2, Name = "SQL practical", Type = AssessmentType.PracticalExam, MaxMarks = 40, Weight = 30 },
        new() { Id = 6, SubjectId = 4, Name = "Case study", Type = AssessmentType.Coursework, MaxMarks = 100, Weight = 50 },
        new() { Id = 7, SubjectId = 4, Name = "Final exam", Type = AssessmentType.UnseenExam, MaxMarks = 100, Weight = 50 }
    ];

    private static Student NewStudent(int id, string number, string name, string email,
        int programmeId, int semesterId, string group, bool isActive = true) => new()
    {
        Id = id,
        StudentNumber = number,
        FullName = name,
        Email = email,
        Phone = "9800000000",
        DateOfBirth = new DateTime(2005, 1 + id % 12, 1 + id),
        ProgrammeId = programmeId,
        SemesterId = semesterId,
        ClassGroup = group,
        IsActive = isActive
    };
}
