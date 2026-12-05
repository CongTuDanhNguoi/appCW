# Music Festival Operations System (COMP1551 coursework)

C# (.NET 8) application with a MySQL database for managing performers, crew and vendors.

## Contents
- `FestivalApp/` - console application (MVC, three layers)
- `FestivalApp.WinForms/` - additional Windows Forms view sharing the same business and data layers
- `databasescheme.sql`, `sampledata.sql` - rebuild the database from scratch

## Run
1. Run `databasescheme.sql`, then `sampledata.sql` on MySQL 8 (the first script drops and recreates `festival_ops`).
2. Set your MySQL password in `Program.cs` if needed, or set the `FESTIVAL_DB` environment variable.
3. Open `FestivalApp.sln` in Visual Studio, or run `dotnet run --project FestivalApp`.

## Use of AI
The source code and SQL scripts in this repository were generated with Claude (Anthropic, 2026).
