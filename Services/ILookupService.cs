using GradeBook.Models;

namespace GradeBook.Services;

/// <summary>Provides the lists used in dropdowns.</summary>
public interface ILookupService
{
    Task<List<Programme>> GetProgrammesAsync();
    Task<List<Semester>> GetSemestersAsync();
}
