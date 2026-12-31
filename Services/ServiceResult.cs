namespace GradeBook.Services;

/// <summary>Tells the page whether a save worked and, if not, what to show the user.</summary>
public record ServiceResult(bool Success, string Message = "")
{
    public static ServiceResult Ok() => new(true);
    public static ServiceResult Fail(string message) => new(false, message);
}
