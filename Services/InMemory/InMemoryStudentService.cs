using GradeBook.Models;

namespace GradeBook.Services.InMemory;

// Temporary: keeps students in a list so the UI can be built and tried first.
// It will be replaced by a SQLite version that implements the same interface.
public class InMemoryStudentService : IStudentService
{
    private readonly List<Student> _students = SampleData.CreateStudents();

    public Task<List<Student>> GetAllAsync() =>
        Task.FromResult(_students.OrderBy(s => s.FullName).ToList());

    public Task<ServiceResult> SaveAsync(Student student)
    {
        bool numberTaken = _students.Any(s =>
            s.Id != student.Id &&
            s.StudentNumber.Equals(student.StudentNumber, StringComparison.OrdinalIgnoreCase));

        if (numberTaken)
        {
            return Task.FromResult(ServiceResult.Fail(
                $"Student ID {student.StudentNumber} is already used by another student."));
        }

        if (student.Id == 0)
        {
            student.Id = _students.Select(s => s.Id).DefaultIfEmpty().Max() + 1;
            _students.Add(student);
        }
        else
        {
            int index = _students.FindIndex(s => s.Id == student.Id);
            if (index < 0)
            {
                return Task.FromResult(ServiceResult.Fail("This student no longer exists."));
            }

            _students[index] = student;
        }

        return Task.FromResult(ServiceResult.Ok());
    }

    public Task SetActiveAsync(int studentId, bool isActive)
    {
        Student? student = _students.Find(s => s.Id == studentId);
        if (student is not null)
        {
            student.IsActive = isActive;
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int studentId)
    {
        _students.RemoveAll(s => s.Id == studentId);
        return Task.CompletedTask;
    }
}
