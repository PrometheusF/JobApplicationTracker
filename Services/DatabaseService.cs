using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using JobApplicationTracker.Models;

namespace JobApplicationTracker.Services
{
    public class DatabaseService
    {
        private const string ConnectionString = "Data Source=jobs.db";

        public DatabaseService()
        {
            CreateTable();
        }

        private void CreateTable()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string query = @"
                CREATE TABLE IF NOT EXISTS JobApplications (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Company TEXT NOT NULL,
                    Position TEXT NOT NULL,
                    Location TEXT,
                    Status TEXT,
                    Notes TEXT,
                    ApplicationDate TEXT
                );
            ";

            using var command = new SqliteCommand(query, connection);
            command.ExecuteNonQuery();
        }

        public List<JobApplication> GetApplications()
        {
            var applications = new List<JobApplication>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string query = "SELECT * FROM JobApplications ORDER BY ApplicationDate DESC";

            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                applications.Add(new JobApplication
                {
                    Id = reader.GetInt32(0),
                    Company = reader.GetString(1),
                    Position = reader.GetString(2),
                    Location = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Status = reader.IsDBNull(4) ? "Applied" : reader.GetString(4),
                    Notes = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    ApplicationDate = DateTime.Parse(reader.GetString(6))
                });
            }

            return applications;
        }

        public void AddApplication(JobApplication application)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string query = @"
                INSERT INTO JobApplications 
                (Company, Position, Location, Status, Notes, ApplicationDate)
                VALUES 
                (@Company, @Position, @Location, @Status, @Notes, @ApplicationDate);
            ";

            using var command = new SqliteCommand(query, connection);
            AddParameters(command, application);
            command.ExecuteNonQuery();
        }

        public void UpdateApplication(JobApplication application)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string query = @"
                UPDATE JobApplications
                SET Company = @Company,
                    Position = @Position,
                    Location = @Location,
                    Status = @Status,
                    Notes = @Notes,
                    ApplicationDate = @ApplicationDate
                WHERE Id = @Id;
            ";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Id", application.Id);
            AddParameters(command, application);
            command.ExecuteNonQuery();
        }

        public void DeleteApplication(int id)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string query = "DELETE FROM JobApplications WHERE Id = @Id";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.ExecuteNonQuery();
        }

        private void AddParameters(SqliteCommand command, JobApplication application)
        {
            command.Parameters.AddWithValue("@Company", application.Company);
            command.Parameters.AddWithValue("@Position", application.Position);
            command.Parameters.AddWithValue("@Location", application.Location);
            command.Parameters.AddWithValue("@Status", application.Status);
            command.Parameters.AddWithValue("@Notes", application.Notes);
            command.Parameters.AddWithValue("@ApplicationDate", application.ApplicationDate.ToString("yyyy-MM-dd"));
        }
    }
}