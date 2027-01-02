namespace GradeBook.Components.Layout;

/// <summary>Remembers the chosen theme when moving between the sign-in pages and the app.</summary>
public class ThemeState
{
    // TODO: save this choice with the user's settings once the database is added.
    public bool IsDarkMode { get; set; }
}
