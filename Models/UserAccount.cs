namespace GradeBook.Models;

/// <summary>Someone who can sign in to the app.</summary>
public class UserAccount
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";

    /// <summary>Used to sign in. Must be unique.</summary>
    public string Email { get; set; } = "";

    /// <summary>Salted hash made by PasswordHasher. The password itself is never stored.</summary>
    public string PasswordHash { get; set; } = "";
}
