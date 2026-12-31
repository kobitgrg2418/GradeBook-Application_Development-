using GradeBook.Models;

namespace GradeBook.Services.InMemory;

public class InMemoryLookupService : ILookupService
{
    public Task<List<Programme>> GetProgrammesAsync() => Task.FromResult(SampleData.Programmes);

    public Task<List<Semester>> GetSemestersAsync() => Task.FromResult(SampleData.Semesters);
}
