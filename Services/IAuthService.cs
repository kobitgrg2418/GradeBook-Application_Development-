using GradeBook.Models;

namespace GradeBook.Services;

public interface IAuthService
{
    /// <summary>The signed-in user, or null when nobody is signed in.</summary>
    UserAccount? CurrentUser { get; }

    Task<ServiceResult> SignInAsync(string email, string password);

    /// <summary>Creates the account and signs the new user in.</summary>
    Task<ServiceResult> RegisterAsync(string fullName, string email, string password);

    void SignOut();
}
