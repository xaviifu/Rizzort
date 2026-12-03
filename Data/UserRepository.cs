using System;
using Microsoft.Data.SqlClient;
using Rizzort.Helpers;
using Rizzort.Models;

namespace Rizzort.Data
{
    // Saves and checks user accounts.
    public class UserRepository
    {
        // Returns the user when the password is right, otherwise null.
        public User Authenticate(string username, string password)
        {
            using (SqlConnection connection = DatabaseHelper.OpenConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT Id, Username, FullName, Role, PasswordHash, Salt FROM dbo.Users WHERE Username = @username";
                command.Parameters.AddWithValue("@username", username);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    if (!PasswordHasher.Verify(password, reader.GetString(4), reader.GetString(5))) return null;
                    return new User(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3));
                }
            }
        }

        public User Register(string username, string fullName, string password, string role = "Staff")
        {
            using (SqlConnection connection = DatabaseHelper.OpenConnection())
            {
                using (SqlCommand check = connection.CreateCommand())
                {
                    check.CommandText = "SELECT COUNT(*) FROM dbo.Users WHERE Username = @username";
                    check.Parameters.AddWithValue("@username", username);
                    if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        throw new InvalidOperationException("That username is already taken.");
                }

                string salt = PasswordHasher.GenerateSalt();
                using (SqlCommand insert = connection.CreateCommand())
                {
                    insert.CommandText =
                        "INSERT INTO dbo.Users (Username, FullName, PasswordHash, Salt, Role) " +
                        "OUTPUT INSERTED.Id " +
                        "VALUES (@username, @fullName, @hash, @salt, @role)";
                    insert.Parameters.AddWithValue("@username", username);
                    insert.Parameters.AddWithValue("@fullName", fullName);
                    insert.Parameters.AddWithValue("@hash", PasswordHasher.Hash(password, salt));
                    insert.Parameters.AddWithValue("@salt", salt);
                    insert.Parameters.AddWithValue("@role", role);
                    int id = Convert.ToInt32(insert.ExecuteScalar());
                    return new User(id, username, fullName, role);
                }
            }
        }

        // Creates admin / admin123 when there are no accounts yet.
        public void EnsureDefaultAdmin()
        {
            int count;
            using (SqlConnection connection = DatabaseHelper.OpenConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT COUNT(*) FROM dbo.Users";
                count = Convert.ToInt32(command.ExecuteScalar());
            }

            if (count == 0)
                Register("admin", "Resort Administrator", "admin123", "Administrator");
        }
    }
}
