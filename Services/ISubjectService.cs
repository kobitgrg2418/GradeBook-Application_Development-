using GradeBook.Models;

namespace GradeBook.Services;

public interface ISubjectService
{
    Task<List<Subject>> GetAllAsync();
    Task<ServiceResult> SaveAsync(Subject subject);

    /// <summary>Deletes the subject together with its assessment components.</summary>
    Task DeleteAsync(int subjectId);

    Task<List<AssessmentComponent>> GetComponentsAsync(int subjectId);
    Task<ServiceResult> SaveComponentAsync(AssessmentComponent component);
    Task DeleteComponentAsync(int componentId);
}
