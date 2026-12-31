using GradeBook.Models;

namespace GradeBook.Services;

public interface IStudentService
{
    Task<List<Student>> GetAllAsync();

    /// <summary>Adds the student when Id is 0, otherwise updates the existing one.</summary>
    Task<ServiceResult> SaveAsync(Student student);

    Task SetActiveAsync(int studentId, bool isActive);
    Task DeleteAsync(int studentId);
}
