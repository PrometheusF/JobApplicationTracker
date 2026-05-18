# Job Application Tracker

A desktop application built with C#, WPF, and SQLite to track job applications in a clean and organized way.

This project helps users save job applications, update their status, search through applications, filter by status, and keep all data locally in a SQLite database.

## Features

- Add new job applications
- Update selected applications
- Delete selected applications
- Clear form fields
- Search by company, position, or location
- Filter applications by status
- Track application status: Applied, Interview, Rejected, Offer
- Dashboard summary cards for Total, Applied, Interview, Rejected, and Offer applications
- Local data storage using SQLite

## Technologies Used

- C#
- WPF
- XAML
- SQLite
- Microsoft.Data.Sqlite
- MVVM pattern
- Git and GitHub

## Project Structure

JobApplicationTracker/
Commands/
RelayCommand.cs
Models/
JobApplication.cs
Services/
DatabaseService.cs
ViewModels/
MainViewModel.cs
MainWindow.xaml
MainWindow.xaml.cs
JobApplicationTracker.csproj

## How to Run

Clone the repository:

git clone https://github.com/PrometheusF/JobApplicationTracker.git

Open the project folder:

cd JobApplicationTracker

Restore dependencies:

dotnet restore

Run the application:

dotnet run

## Database

The application uses a local SQLite database file named jobs.db. The database is created automatically when the application starts.

## What I Learned

- Building desktop applications with WPF
- Applying a simple MVVM structure
- Using SQLite for local data storage
- Creating CRUD operations
- Working with data binding and ObservableCollection
- Implementing search and filter functionality
- Designing a basic dashboard-style interface

## Author

Developed by Deniz Celebi.