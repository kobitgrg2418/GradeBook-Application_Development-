# GradeBook

Student Grade Management System. Desktop app built with .NET MAUI Blazor Hybrid.

## Run it

1. Install the .NET 10 SDK and Visual Studio with the **.NET Multi-platform App UI development** workload.
2. Open `GradeBook.csproj`, choose **Windows Machine** and press F5.

## Milestone 1

Finished UI:

- Student Management: list, search, programme filter, paging, add, edit, deactivate, delete, photo
- Subject and Assessment Management: subjects, components, maximum marks and weights
- Sign in and register: new accounts, sign out, and pages hidden until you sign in

Data is sample data held in memory, so changes and new accounts are lost when the app closes. SQLite comes next.

## Folders

- `Models`: the data classes
- `Services`: interfaces used by the pages, and the temporary in-memory versions
- `Components/Pages`: one file per page
- `Components/Dialogs`: the add and edit forms
- `Components/Shared`: small parts used by the pages

## Third-party

- [MudBlazor](https://github.com/MudBlazor/MudBlazor) (MIT)
- [Geist fonts](https://www.npmjs.com/package/geist) (SIL Open Font License, see `wwwroot/fonts/OFL.txt`)
