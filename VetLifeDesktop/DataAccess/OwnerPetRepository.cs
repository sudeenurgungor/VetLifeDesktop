using System;
using System.Collections.Generic;
using System.Data;
using VetLifeDesktop.Models;

namespace VetLifeDesktop.DataAccess
{
    public class OwnerPetRepository
    {
        public DataTable GetOwnersTable(string search = "")
        {
            var dt = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT Id, FullName AS 'Full Name', Phone AS 'Phone', Email AS 'Email', 
                       Address AS 'Address', IFNULL(Username, '') AS 'Portal Username'
                FROM Owners
                WHERE FullName LIKE @q OR Phone LIKE @q
                ORDER BY Id DESC;";
            cmd.Parameters.AddWithValue("@q", $"%{search}%");

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }

        public List<Owner> GetOwnersList()
        {
            var list = new List<Owner>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, FullName, Phone FROM Owners ORDER BY FullName ASC;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Owner
                {
                    Id = reader.GetInt32(0),
                    FullName = $"{reader.GetString(1)} ({reader.GetString(2)})"
                });
            }
            return list;
        }

        public void AddOwner(Owner owner)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Owners (FullName, Phone, Email, Address, Username, Password, CreatedAt)
                VALUES (@name, @phone, @email, @address, @username, @password, @now);";
            cmd.Parameters.AddWithValue("@name", owner.FullName);
            cmd.Parameters.AddWithValue("@phone", owner.Phone);
            cmd.Parameters.AddWithValue("@email", owner.Email);
            cmd.Parameters.AddWithValue("@address", owner.Address);
            cmd.Parameters.AddWithValue("@username", string.IsNullOrWhiteSpace(owner.Username) ? DBNull.Value : owner.Username);
            cmd.Parameters.AddWithValue("@password", string.IsNullOrWhiteSpace(owner.Password) ? "1234" : owner.Password);
            cmd.Parameters.AddWithValue("@now", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.ExecuteNonQuery();
        }

        public void UpdateOwner(Owner owner)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Owners 
                SET FullName = @name, Phone = @phone, Email = @email, Address = @address,
                    Username = @username
                WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", owner.Id);
            cmd.Parameters.AddWithValue("@name", owner.FullName);
            cmd.Parameters.AddWithValue("@phone", owner.Phone);
            cmd.Parameters.AddWithValue("@email", owner.Email);
            cmd.Parameters.AddWithValue("@address", owner.Address);
            cmd.Parameters.AddWithValue("@username", string.IsNullOrWhiteSpace(owner.Username) ? DBNull.Value : owner.Username);
            cmd.ExecuteNonQuery();
        }

        public void DeleteOwner(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Owners WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public DataTable GetPetsTable(string speciesFilter = "All")
        {
            var dt = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            if (speciesFilter == "All")
            {
                cmd.CommandText = @"
                    SELECT p.Id, p.OwnerId, p.Name AS 'Pet Name', o.FullName AS 'Owner', 
                           p.Species AS 'Species', p.Breed AS 'Breed', p.Age AS 'Age', p.ChipNumber AS 'Chip No'
                    FROM Pets p
                    INNER JOIN Owners o ON p.OwnerId = o.Id
                    ORDER BY p.Id DESC;";
            }
            else
            {
                cmd.CommandText = @"
                    SELECT p.Id, p.OwnerId, p.Name AS 'Pet Name', o.FullName AS 'Owner', 
                           p.Species AS 'Species', p.Breed AS 'Breed', p.Age AS 'Age', p.ChipNumber AS 'Chip No'
                    FROM Pets p
                    INNER JOIN Owners o ON p.OwnerId = o.Id
                    WHERE p.Species = @species
                    ORDER BY p.Id DESC;";
                cmd.Parameters.AddWithValue("@species", speciesFilter);
            }

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }

        public DataTable GetPetsByOwnerTable(int ownerId)
        {
            var dt = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, Name AS 'Pet Name', Species AS 'Species', Breed AS 'Breed', Age AS 'Age', ChipNumber AS 'Chip No'
                FROM Pets
                WHERE OwnerId = @ownerId
                ORDER BY Id DESC;";
            cmd.Parameters.AddWithValue("@ownerId", ownerId);

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }

        public void AddPet(Pet pet)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Pets (OwnerId, Name, Species, Breed, Age, ChipNumber, CreatedAt)
                VALUES (@ownerId, @name, @species, @breed, @age, @chip, @now);";
            cmd.Parameters.AddWithValue("@ownerId", pet.OwnerId);
            cmd.Parameters.AddWithValue("@name", pet.Name);
            cmd.Parameters.AddWithValue("@species", pet.Species);
            cmd.Parameters.AddWithValue("@breed", pet.Breed);
            cmd.Parameters.AddWithValue("@age", pet.Age);
            cmd.Parameters.AddWithValue("@chip", pet.ChipNumber);
            cmd.Parameters.AddWithValue("@now", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.ExecuteNonQuery();
        }

        public void UpdatePet(Pet pet)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Pets 
                SET OwnerId = @ownerId, Name = @name, Species = @species, Breed = @breed, Age = @age, ChipNumber = @chip
                WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", pet.Id);
            cmd.Parameters.AddWithValue("@ownerId", pet.OwnerId);
            cmd.Parameters.AddWithValue("@name", pet.Name);
            cmd.Parameters.AddWithValue("@species", pet.Species);
            cmd.Parameters.AddWithValue("@breed", pet.Breed);
            cmd.Parameters.AddWithValue("@age", pet.Age);
            cmd.Parameters.AddWithValue("@chip", pet.ChipNumber);
            cmd.ExecuteNonQuery();
        }

        public void DeletePet(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Pets WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}