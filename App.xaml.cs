namespace GradeBook;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new MainPage())
        {
            Title = "GradeBook",
            Width = 1280,
            Height = 800,
            MinimumWidth = 960,
            MinimumHeight = 640
        };
    }
}
