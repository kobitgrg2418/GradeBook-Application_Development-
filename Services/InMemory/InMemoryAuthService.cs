using GradeBook.Models;

namespace GradeBook.Services.InMemory;

// Temporary: accounts are lost when the app closes.
// It will be replaced by a SQLite version that implements the same interface.
public class InMemoryAuthService : IAuthService
{
    private readonly List<UserAccount> _users = [];

    public UserAccount? CurrentUser { get; private set; }

    public async Task<ServiceResult> SignInAsync(string email, string password)
    {
        UserAccount? user = FindByEmail(email);

        // Hashing is slow on purpose, so it runs in the background to keep the window responsive.
        if (user is null || !await Task.Run(() => PasswordHasher.Verify(password, user.PasswordHash)))
        {
            return ServiceResult.Fail("The email or password is incorrect.");
        }

        CurrentUser = user;
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> RegisterAsync(string fullName, string email, string password)
    {
        if (FindByEmail(email) is not null)
        {
            return ServiceResult.Fail("An account with this email already exists. Sign in instead.");
        }

        var user = new UserAccount
        {
            Id = _users.Count + 1,
            FullName = fullName.Trim(),
            Email = email.Trim(),
            PasswordHash = await Task.Run(() => PasswordHasher.Hash(password))
        };

        _users.Add(user);
        CurrentUser = user;
        return ServiceResult.Ok();
    }

    public void SignOut() => CurrentUser = null;

    private UserAccount? FindByEmail(string email) =>
        _users.Find(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));
}
