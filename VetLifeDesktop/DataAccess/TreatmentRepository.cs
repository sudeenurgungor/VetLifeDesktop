using System;
using System.Data;
using VetLifeDesktop.Models;

namespace VetLifeDesktop.DataAccess
{
    public class TreatmentRepository
    {
        public DataTable GetTreatmentsTable(string search = "")
        {
            var dt = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT 
                    t.Id,
                    t.PetId,
                    p.Name AS 'Pet Name',
                    o.FullName AS 'Owner',
                    t.Diagnosis AS 'Diagnosis / Vaccine',
                    t.ProcedureDetails AS 'Procedure & Prescription',
                    t.Fee AS 'Fee ($)',
                    IFNULL(t.NextVaccineDate, '-') AS 'Next Vaccine Date',
                    t.CreatedAt AS 'Date'
                FROM Treatments t
                INNER JOIN Pets p ON t.PetId = p.Id
                INNER JOIN Owners o ON p.OwnerId = o.Id
                WHERE p.Name LIKE @q OR t.Diagnosis LIKE @q OR o.FullName LIKE @q
                ORDER BY t.Id DESC;";

            cmd.Parameters.AddWithValue("@q", $"%{search}%");

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }

        public DataTable GetTreatmentsByOwnerTable(int ownerId)
        {
            var dt = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT 
                    p.Name AS 'Pet Name',
                    t.Diagnosis AS 'Diagnosis / Vaccine',
                    t.ProcedureDetails AS 'Procedure & Prescription',
                    t.Fee AS 'Fee ($)',
                    IFNULL(t.NextVaccineDate, '-') AS 'Next Vaccine Date',
                    t.CreatedAt AS 'Date'
                FROM Treatments t
                INNER JOIN Pets p ON t.PetId = p.Id
                WHERE p.OwnerId = @ownerId
                ORDER BY t.Id DESC;";
            cmd.Parameters.AddWithValue("@ownerId", ownerId);

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }

        public void AddTreatment(Treatment tr, bool completePendingAppointments)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Treatments (PetId, Diagnosis, ProcedureDetails, Fee, NextVaccineDate, CreatedAt)
                        VALUES (@petId, @diag, @details, @fee, @nextVac, @now);";

                    cmd.Parameters.AddWithValue("@petId", tr.PetId);
                    cmd.Parameters.AddWithValue("@diag", tr.Diagnosis);
                    cmd.Parameters.AddWithValue("@details", tr.ProcedureDetails);
                    cmd.Parameters.AddWithValue("@fee", tr.Fee);
                    cmd.Parameters.AddWithValue("@nextVac", tr.NextVaccineDate.HasValue
                        ? tr.NextVaccineDate.Value.ToString("yyyy-MM-dd")
                        : DBNull.Value);
                    cmd.Parameters.AddWithValue("@now", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    cmd.ExecuteNonQuery();
                }

                if (completePendingAppointments)
                {
                    using var cmdApp = conn.CreateCommand();
                    cmdApp.Transaction = transaction;
                    cmdApp.CommandText = @"
                        UPDATE Appointments 
                        SET Status = 'Completed' 
                        WHERE PetId = @petId AND Status = 'Pending';";
                    cmdApp.Parameters.AddWithValue("@petId", tr.PetId);
                    cmdApp.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void DeleteTreatment(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Treatments WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}