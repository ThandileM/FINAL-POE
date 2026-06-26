using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using CyberSecurityBot.Database;
using Microsoft.Data.SqlClient;

namespace CyberSecurityBot.Database
{
    public class TaskRepository
    {
        DatabaseConnection db = new DatabaseConnection();

        public void AddTask(TaskItem task)
        {
            using (var conn = db.GetConnection())
            {
                MessageBox.Show("Opening connection....");

                conn.Open();

                MessageBox.Show("Connection opened.");
                string sql =
                    @"INSERT INTO Tasks
                    (Title,Description,ReminderDate,IsCompleted)
                
                    VALUES
        
                    (@title,@description,@date,@completed)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@title", task.Title);
                cmd.Parameters.AddWithValue("@description", task.Description);
                cmd.Parameters.AddWithValue("@date",(object?) task.ReminderDate?? DBNull.Value);
                cmd.Parameters.AddWithValue("@completed", task.IsCompleted);

                MessageBox.Show("Executing SQL...");

                cmd.ExecuteNonQuery();

                MessageBox.Show("Insert complete.");
            }
        }

        public List<TaskItem> GetTasks()
        {
            List<TaskItem> list = new List<TaskItem>();

            using (var conn = db.GetConnection())
            {
                MessageBox.Show("Opening connection...");
                conn.Open();


                string sql = "SELECT * FROM Tasks";

                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new TaskItem
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Title = reader.GetString(reader.GetOrdinal("Title")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        ReminderDate = reader.IsDBNull(reader.GetOrdinal("ReminderDate"))
                            ? null
                            : reader.GetDateTime(reader.GetOrdinal("ReminderDate")),
                        IsCompleted = reader.GetBoolean(reader.GetOrdinal("IsCompleted"))
                    });
                }

                return list;
            }
        }
        public void CompleteTask(int id)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();

                string sql = "UPDATE Tasks SET IsCompleted = 1 WHERE Id=@id";

                SqlCommand cmd = new SqlCommand(@sql, conn);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }
        public void DeleteTask(int id)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM Tasks WHERE Id = @id";

                SqlCommand cmd = new SqlCommand(@sql, conn);

                cmd.Parameters.AddWithValue(@"id", id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}

