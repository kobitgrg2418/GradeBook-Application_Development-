using GradeBook.Models;

namespace GradeBook.Services.InMemory;

// Temporary: see the note in InMemoryStudentService.
public class InMemorySubjectService : ISubjectService
{
    private const int FullWeight = 100;

    private readonly List<Subject> _subjects = SampleData.CreateSubjects();
    private readonly List<AssessmentComponent> _components = SampleData.CreateComponents();

    public Task<List<Subject>> GetAllAsync() =>
        Task.FromResult(_subjects.OrderBy(s => s.Code).ToList());

    public Task<ServiceResult> SaveAsync(Subject subject)
    {
        bool codeTaken = _subjects.Any(s =>
            s.Id != subject.Id &&
            s.Code.Equals(subject.Code, StringComparison.OrdinalIgnoreCase));

        if (codeTaken)
        {
            return Task.FromResult(ServiceResult.Fail($"Subject code {subject.Code} already exists."));
        }

        if (subject.Id == 0)
        {
            subject.Id = _subjects.Select(s => s.Id).DefaultIfEmpty().Max() + 1;
            _subjects.Add(subject);
        }
        else
        {
            int index = _subjects.FindIndex(s => s.Id == subject.Id);
            if (index < 0)
            {
                return Task.FromResult(ServiceResult.Fail("This subject no longer exists."));
            }

            _subjects[index] = subject;
        }

        return Task.FromResult(ServiceResult.Ok());
    }

    public Task DeleteAsync(int subjectId)
    {
        _components.RemoveAll(c => c.SubjectId == subjectId);
        _subjects.RemoveAll(s => s.Id == subjectId);
        return Task.CompletedTask;
    }

    public Task<List<AssessmentComponent>> GetComponentsAsync(int subjectId) =>
        Task.FromResult(_components.Where(c => c.SubjectId == subjectId).ToList());

    public Task<ServiceResult> SaveComponentAsync(AssessmentComponent component)
    {
        List<AssessmentComponent> others = _components
            .Where(c => c.SubjectId == component.SubjectId && c.Id != component.Id)
            .ToList();

        if (others.Any(c => c.Name.Equals(component.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return Task.FromResult(ServiceResult.Fail(
                $"This subject already has a component called \"{component.Name}\"."));
        }

        // The weights of one subject can never add up to more than 100%.
        int weightLeft = FullWeight - others.Sum(c => c.Weight);
        if (component.Weight > weightLeft)
        {
            return Task.FromResult(ServiceResult.Fail(
                $"Only {weightLeft}% is left to assign for this subject."));
        }

        if (component.Id == 0)
        {
            component.Id = _components.Select(c => c.Id).DefaultIfEmpty().Max() + 1;
            _components.Add(component);
        }
        else
        {
            int index = _components.FindIndex(c => c.Id == component.Id);
            if (index < 0)
            {
                return Task.FromResult(ServiceResult.Fail("This component no longer exists."));
            }

            _components[index] = component;
        }

        return Task.FromResult(ServiceResult.Ok());
    }

    public Task DeleteComponentAsync(int componentId)
    {
        _components.RemoveAll(c => c.Id == componentId);
        return Task.CompletedTask;
    }
}
