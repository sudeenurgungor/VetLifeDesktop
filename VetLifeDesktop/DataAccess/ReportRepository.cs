using System;
using System.Collections.Generic;
using System.Data;

namespace VetLifeDesktop.DataAccess
{
    public class ReportRepository
    {
        public DataTable GetFinancialReport(DateTime startDate, DateTime endDate)
        {
            var dt = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT 
                    t.Id AS 'Record ID',
                    t.CreatedAt AS 'Date',
                    p.Name AS 'Pet Name',
                    p.Species AS 'Species',
                    o.FullName AS 'Owner',
                    t.Diagnosis AS 'Diagnosis / Procedure',
                    t.Fee AS 'Amount ($)'
                FROM Treatments t
                INNER JOIN Pets p ON t.PetId = p.Id
                INNER JOIN Owners o ON p.OwnerId = o.Id
                WHERE date(t.CreatedAt) BETWEEN date(@start) AND date(@end)
                ORDER BY t.CreatedAt DESC;";

            cmd.Parameters.AddWithValue("@start", startDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@end", endDate.ToString("yyyy-MM-dd"));

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }

        public Dictionary<string, decimal> GetRevenueBySpecies(DateTime startDate, DateTime endDate)
        {
            var result = new Dictionary<string, decimal>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT p.Species, IFNULL(SUM(t.Fee), 0)
                FROM Treatments t
                INNER JOIN Pets p ON t.PetId = p.Id
                WHERE date(t.CreatedAt) BETWEEN date(@start) AND date(@end)
                GROUP BY p.Species
                ORDER BY SUM(t.Fee) DESC;";

            cmd.Parameters.AddWithValue("@start", startDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@end", endDate.ToString("yyyy-MM-dd"));

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result[reader.GetString(0)] = Convert.ToDecimal(reader.GetValue(1));
            }
            return result;
        }

        public DataTable GetUpcomingVaccines()
        {
            var dt = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT 
                    p.Name AS 'Pet Name',
                    p.Species AS 'Species',
                    o.FullName AS 'Owner',
                    o.Phone AS 'Phone',
                    t.Diagnosis AS 'Vaccine Administered',
                    t.NextVaccineDate AS 'Next Due Date'
                FROM Treatments t
                INNER JOIN Pets p ON t.PetId = p.Id
                INNER JOIN Owners o ON p.OwnerId = o.Id
                WHERE t.NextVaccineDate IS NOT NULL AND t.NextVaccineDate != ''
                ORDER BY t.NextVaccineDate ASC;";

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }
    }
}