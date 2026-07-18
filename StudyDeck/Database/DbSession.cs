using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using StudyDeck.Models;
using System;
using System.Collections.Generic;
using System.IO;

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

            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found in appsettings.json.");
        }

        public void InsertStack(string stackName)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("INSERT INTO Stacks (Name) VALUES (@Name)", connection);
            command.Parameters.AddWithValue("@Name", stackName);
            command.ExecuteNonQuery();
        }

        public void DeleteStack(string stackName)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("DELETE FROM Stacks WHERE Name = @Name", connection);
            command.Parameters.AddWithValue("@Name", stackName);
            command.ExecuteNonQuery();
        }

        public void UpdateStack(string oldName, string newName)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand(
                "UPDATE Stacks SET Name = @NewName WHERE Name = @OldName", connection);
            command.Parameters.AddWithValue("@NewName", newName);
            command.Parameters.AddWithValue("@OldName", oldName);
            command.ExecuteNonQuery();
        }

        public int IsStackExists(string stackName)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand(
                "SELECT COUNT(*) FROM Stacks WHERE Name = @Name", connection);
            command.Parameters.AddWithValue("@Name", stackName);
            return (int)command.ExecuteScalar();
        }

        public int GetStackId(string stackName)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand(
                "SELECT Id FROM Stacks WHERE Name = @Name", connection);
            command.Parameters.AddWithValue("@Name", stackName);
            var result = command.ExecuteScalar();
            return result == null ? -1 : (int)result;
        }

        public List<string> GetAllStacks()
        {
            var stacks = new List<string>();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT Name FROM Stacks ORDER BY Name", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
                stacks.Add(reader.GetString(0));

            return stacks;
        }

        public void InsertFlashCard(string stackName, string question, string answer)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand(
                "INSERT INTO FlashCards (StackName, Question, Answer) VALUES (@StackName, @Question, @Answer)",
                connection);
            command.Parameters.AddWithValue("@StackName", stackName);
            command.Parameters.AddWithValue("@Question", question);
            command.Parameters.AddWithValue("@Answer", answer);
            command.ExecuteNonQuery();
        }

        public void DeleteFlashCard(int flashcardId)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("DELETE FROM FlashCards WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", flashcardId);
            command.ExecuteNonQuery();
        }

        public void UpdateFlashCard(int flashcardId, string question, string answer)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand(
                "UPDATE FlashCards SET Question = @Question, Answer = @Answer WHERE Id = @Id",
                connection);
            command.Parameters.AddWithValue("@Question", question);
            command.Parameters.AddWithValue("@Answer", answer);
            command.Parameters.AddWithValue("@Id", flashcardId);
            command.ExecuteNonQuery();
        }

        public int IsFlashCardExists(int flashcardId)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand(
                "SELECT COUNT(*) FROM FlashCards WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", flashcardId);
            return (int)command.ExecuteScalar();
        }

        public List<FlashCard> GetFlashCardsByStack(string stackName)
        {
            var cards = new List<FlashCard>();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand(
                "SELECT Id, StackId, Question, Answer FROM FlashCards WHERE StackName = @StackName",
                connection);
            command.Parameters.AddWithValue("@StackName", stackName);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                cards.Add(new FlashCard
                {
                    Id = reader.GetInt32(0),
                    StackId = reader.GetInt32(1),
                    Question = reader.GetString(2),
                    Answer = reader.GetString(3)
                });
            }

            return cards;
        }
    }
}