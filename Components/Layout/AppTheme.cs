using MudBlazor;

namespace GradeBook.Components.Layout;

/// <summary>Colours and fonts for both themes. Orange is the only accent colour.</summary>
public static class AppTheme
{
    private static readonly string[] BodyFont = ["Geist", "Segoe UI", "sans-serif"];

    public static readonly MudTheme Theme = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#141414",
            PrimaryContrastText = "#f1f1f1",
            Secondary = "#f97a0b",
            Background = "#cfcfcf",
            Surface = "#e8e8e8",
            TextPrimary = "#141414",
            TextSecondary = "#5c5c5c",
            ActionDefault = "#3a3a3a",
            TableLines = "#d3d3d3",
            LinesInputs = "#8c8c8c"
        },
        PaletteDark = new PaletteDark
        {
            Primary = "#f3efe9",
            PrimaryContrastText = "#141414",
            Secondary = "#ff4e20",
            Background = "#2a2623",
            Surface = "#141516",
            TextPrimary = "#f3efe9",
            TextSecondary = "#a8a39c",
            ActionDefault = "#c9c4bc",
            TableLines = "#2a2b2c",
            LinesInputs = "#6d6a66"
        },
        LayoutProperties = new LayoutProperties { DefaultBorderRadius = "14px" },
        Typography = new Typography
        {
            Default = new DefaultTypography { FontFamily = BodyFont },
            Button = new ButtonTypography { FontFamily = BodyFont, TextTransform = "none" }
        }
    };
}
