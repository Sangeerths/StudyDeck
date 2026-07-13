using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyDeck.Database
{
    public class DbSession
    {
        private readonly string _connectionString;
        public DbSession()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        public void InsertStack(string stackName)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("INSERT INTO Stacks (Name) VALUES (@Name)", connection);
                command.Parameters.AddWithValue("@Name", stackName);
                command.ExecuteNonQuery();
            }
        }

        public void InsertFlashcard(int stackId, string question, string answer)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("INSERT INTO Flashcards (StackId, Question, Answer) VALUES (@StackId, @Question, @Answer)", connection);
                command.Parameters.AddWithValue("@StackId", stackId);
                command.Parameters.AddWithValue("@Question", question);
                command.Parameters.AddWithValue("@Answer", answer);
                command.ExecuteNonQuery();
            }
        }


        public void DeleteStack(string stackName)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Stacks WHERE Name = @stackName", connection);
                command.Parameters.AddWithValue("@Name", stackName);
                command.ExecuteNonQuery();
            }
        }

        public int DeleteFlashcard(int flashcardId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Flashcards WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", flashcardId);
                return command.ExecuteNonQuery();
            }
        }

        public int IsStackExists(string stackName)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT COUNT(*) FROM Stacks WHERE Name = @Name", connection);
                command.Parameters.AddWithValue("@Name", stackName);
                return (int)command.ExecuteScalar();
            }
        }

        public int IsFlashcardExists(int stackId, string question)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT COUNT(*) FROM Flashcards WHERE StackId = @StackId AND Question = @Question", connection);
                command.Parameters.AddWithValue("@StackId", stackId);
                command.Parameters.AddWithValue("@Question", question);
                return (int)command.ExecuteScalar();
            }
        }

        }
}
