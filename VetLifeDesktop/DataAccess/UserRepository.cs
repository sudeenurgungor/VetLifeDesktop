using System;
using System.Collections.Generic;
using VetLifeDesktop.Models;

namespace VetLifeDesktop.DataAccess
{
    public class UserRepository
    {
        public User? LoginStaff(string username, string password)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT Id, FullName, Username, Password, Role, CreatedAt 
                FROM Users 
                WHERE Username = @username AND Password = @password 
                LIMIT 1;";

            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Username = reader.GetString(2),
                    Password = reader.GetString(3),
                    Role = reader.GetString(4),
                    CreatedAt = DateTime.Parse(reader.GetString(5))
                };
            }
            return null;
        }

        public Owner? LoginCustomer(string username, string password)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT Id, FullName, Phone, IFNULL(Email, ''), IFNULL(Address, ''), Username, Password
                FROM Owners
                WHERE Username = @username AND Password = @password
                LIMIT 1;";

            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Owner
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Phone = reader.GetString(2),
                    Email = reader.GetString(3),
                    Address = reader.GetString(4),
                    Username = reader.GetString(5),
                    Password = reader.GetString(6)
                };
            }
            return null;
        }

        public bool IsCustomerUsernameTaken(string username)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Owners WHERE Username = @username;";
            cmd.Parameters.AddWithValue("@username", username);
            return (long)(cmd.ExecuteScalar() ?? 0) > 0;
        }

        public Owner RegisterCustomer(string fullName, string phone, string email, string address, string username, string password)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                INSERT INTO Owners (FullName, Phone, Email, Address, Username, Password, CreatedAt)
                VALUES (@name, @phone, @email, @address, @username, @password, @now);
                SELECT last_insert_rowid();";

            cmd.Parameters.AddWithValue("@name", fullName);
            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);
            cmd.Parameters.AddWithValue("@now", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            int newId = Convert.ToInt32(cmd.ExecuteScalar());
            return new Owner
            {
                Id = newId,
                FullName = fullName,
                Phone = phone,
                Email = email,
                Address = address,
                Username = username,
                Password = password
            };
        }

        public List<User> GetAllVets()
        {
            var vets = new List<User>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = "SELECT Id, FullName, Username, Role FROM Users;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                vets.Add(new User
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Username = reader.GetString(2),
                    Role = reader.GetString(3)
                });
            }
            return vets;
        }
    }
}