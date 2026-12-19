using System;
using System.Collections.Generic;
using System.Data;
using VetLifeDesktop.Models;

namespace VetLifeDesktop.DataAccess
{
    public class AppointmentRepository
    {
        public List<Pet> GetPetsForCombo()
        {
            var list = new List<Pet>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT p.Id, p.Name, o.FullName 
                FROM Pets p
                INNER JOIN Owners o ON p.OwnerId = o.Id
                ORDER BY p.Name ASC;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Pet
                {
                    Id = reader.GetInt32(0),
                    Name = $"{reader.GetString(1)} (Owner: {reader.GetString(2)})"
                });
            }
            return list;
        }

        public List<Pet> GetPetsForOwnerCombo(int ownerId)
        {
            var list = new List<Pet>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = "SELECT Id, Name, Species FROM Pets WHERE OwnerId = @ownerId ORDER BY Name ASC;";
            cmd.Parameters.AddWithValue("@ownerId", ownerId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Pet
                {
                    Id = reader.GetInt32(0),
                    Name = $"{reader.GetString(1)} ({reader.GetString(2)})"
                });
            }
            return list;
        }

        public DataTable GetAppointmentsTable(bool onlyPending = false)
        {
            var dt = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            string whereClause = onlyPending ? "WHERE a.Status = 'Pending'" : "";

            cmd.CommandText = $@"
                SELECT 
                    a.Id,
                    a.PetId,
                    a.VetId,
                    p.Name AS 'Pet Name',
                    o.FullName AS 'Owner',
                    u.FullName AS 'Veterinarian',
                    a.AppointmentDate AS 'Date & Time',
                    a.Reason AS 'Reason / Symptoms',
                    a.Status AS 'Status'
                FROM Appointments a
                INNER JOIN Pets p ON a.PetId = p.Id
                INNER JOIN Owners o ON p.OwnerId = o.Id
                INNER JOIN Users u ON a.VetId = u.Id
                {whereClause}
                ORDER BY a.AppointmentDate DESC;";

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }

        public DataTable GetAppointmentsByOwnerTable(int ownerId)
        {
            var dt = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT 
                    a.Id,
                    p.Name AS 'Pet Name',
                    u.FullName AS 'Veterinarian',
                    a.AppointmentDate AS 'Date & Time',
                    a.Reason AS 'Reason / Symptoms',
                    a.Status AS 'Status'
                FROM Appointments a
                INNER JOIN Pets p ON a.PetId = p.Id
                INNER JOIN Users u ON a.VetId = u.Id
                WHERE p.OwnerId = @ownerId
                ORDER BY a.AppointmentDate DESC;";
            cmd.Parameters.AddWithValue("@ownerId", ownerId);

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }

        public bool HasConflict(int vetId, DateTime targetDate, int excludeAppointmentId = 0)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            string startRange = targetDate.AddMinutes(-29).ToString("yyyy-MM-dd HH:mm");
            string endRange = targetDate.AddMinutes(29).ToString("yyyy-MM-dd HH:mm");

            cmd.CommandText = @"
                SELECT COUNT(*) FROM Appointments
                WHERE VetId = @vetId
                  AND Status = 'Pending'
                  AND Id != @excludeId
                  AND AppointmentDate BETWEEN @start AND @end;";

            cmd.Parameters.AddWithValue("@vetId", vetId);
            cmd.Parameters.AddWithValue("@excludeId", excludeAppointmentId);
            cmd.Parameters.AddWithValue("@start", startRange);
            cmd.Parameters.AddWithValue("@end", endRange);

            long count = (long)(cmd.ExecuteScalar() ?? 0);
            return count > 0;
        }

        public void AddAppointment(Appointment app)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                INSERT INTO Appointments (PetId, VetId, AppointmentDate, Reason, Status, CreatedAt)
                VALUES (@petId, @vetId, @date, @reason, @status, @now);";

            cmd.Parameters.AddWithValue("@petId", app.PetId);
            cmd.Parameters.AddWithValue("@vetId", app.VetId);
            cmd.Parameters.AddWithValue("@date", app.AppointmentDate.ToString("yyyy-MM-dd HH:mm"));
            cmd.Parameters.AddWithValue("@reason", app.Reason);
            cmd.Parameters.AddWithValue("@status", app.Status);
            cmd.Parameters.AddWithValue("@now", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.ExecuteNonQuery();
        }

        public void UpdateAppointment(Appointment app)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                UPDATE Appointments
                SET PetId = @petId, VetId = @vetId, AppointmentDate = @date, Reason = @reason, Status = @status
                WHERE Id = @id;";

            cmd.Parameters.AddWithValue("@id", app.Id);
            cmd.Parameters.AddWithValue("@petId", app.PetId);
            cmd.Parameters.AddWithValue("@vetId", app.VetId);
            cmd.Parameters.AddWithValue("@date", app.AppointmentDate.ToString("yyyy-MM-dd HH:mm"));
            cmd.Parameters.AddWithValue("@reason", app.Reason);
            cmd.Parameters.AddWithValue("@status", app.Status);
            cmd.ExecuteNonQuery();
        }

        public void CancelAppointment(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Appointments SET Status = 'Cancelled' WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteAppointment(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Appointments WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}