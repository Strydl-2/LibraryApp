# LibraryApp

A .NET MAUI library desk app for managing books, members and loans. Built for CET 301.

## Pages
- **Books**: add, edit, delete and search books; mark books out of service; lend and return books
- **Members**: add, edit and delete members with email validation
- **Choose a member**: opens from Books when lending a book

## Rules
- Books on loan cannot be deleted
- Members with a book on loan cannot be deleted
- Out-of-service books cannot be lent
- Books on loan are shown in yellow, out-of-service books in red

## Tech
- .NET 10 MAUI, MVVM with CommunityToolkit.Mvvm
- SQLite (sqlite-net-pcl) with a repository and dependency injection

## Run
Open `LibraryApp.slnx` in Visual Studio and run on an Android emulator.
The database is created and filled with sample books and members on first launch.

## Notes
- Early commits use past tense; later commits use the proper style.