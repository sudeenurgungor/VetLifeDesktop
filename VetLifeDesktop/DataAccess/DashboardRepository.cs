using System;
using System.Data;

namespace VetLifeDesktop.DataAccess
{
    public class DashboardStats
    {
        public long TotalOwners { get; set; }
        public long TotalPets { get; set; }
        public long PendingAppointments { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class DashboardRepository
    {
        public DashboardStats GetStats()
        {
            var stats = new DashboardStats();

            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = "SELECT COUNT(*) FROM Owners;";
            stats.TotalOwners = (long)(cmd.ExecuteScalar() ?? 0);

            cmd.CommandText = "SELECT COUNT(*) FROM Pets;";
            stats.TotalPets = (long)(cmd.ExecuteScalar() ?? 0);

            cmd.CommandText = "SELECT COUNT(*) FROM Appointments WHERE Status = 'Pending';";
            stats.PendingAppointments = (long)(cmd.ExecuteScalar() ?? 0);

            cmd.CommandText = "SELECT IFNULL(SUM(Fee), 0) FROM Treatments;";
            stats.TotalRevenue = Convert.ToDecimal(cmd.ExecuteScalar() ?? 0);

            return stats;
        }

        public DataTable GetUpcomingAppointments()
        {
            var dt = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT 
                    a.Id AS 'ID',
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
                ORDER BY a.AppointmentDate ASC
                LIMIT 20;";

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }
    }
}