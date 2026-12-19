using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace VetLifeDesktop.DataAccess
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString = "Data Source=vetlife.db";

        public static SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using var pragmaCmd = conn.CreateCommand();
            pragmaCmd.CommandText = "PRAGMA foreign_keys = ON;";
            pragmaCmd.ExecuteNonQuery();

            return conn;
        }

        public static void InitializeDatabase()
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = conn.CreateCommand();

                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Username TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL,
                        Role TEXT NOT NULL,
                        CreatedAt TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Owners (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Phone TEXT NOT NULL,
                        Email TEXT,
                        Address TEXT,
                        Username TEXT UNIQUE,
                        Password TEXT,
                        CreatedAt TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Pets (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        OwnerId INTEGER NOT NULL,
                        Name TEXT NOT NULL,
                        Species TEXT NOT NULL,
                        Breed TEXT,
                        Age INTEGER NOT NULL,
                        ChipNumber TEXT,
                        CreatedAt TEXT NOT NULL,
                        FOREIGN KEY (OwnerId) REFERENCES Owners(Id) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS Appointments (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        PetId INTEGER NOT NULL,
                        VetId INTEGER NOT NULL,
                        AppointmentDate TEXT NOT NULL,
                        Reason TEXT NOT NULL,
                        Status TEXT NOT NULL,
                        CreatedAt TEXT NOT NULL,
                        FOREIGN KEY (PetId) REFERENCES Pets(Id) ON DELETE CASCADE,
                        FOREIGN KEY (VetId) REFERENCES Users(Id)
                    );

                    CREATE TABLE IF NOT EXISTS Treatments (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        PetId INTEGER NOT NULL,
                        Diagnosis TEXT NOT NULL,
                        ProcedureDetails TEXT,
                        Fee REAL NOT NULL,
                        NextVaccineDate TEXT,
                        CreatedAt TEXT NOT NULL,
                        FOREIGN KEY (PetId) REFERENCES Pets(Id) ON DELETE CASCADE
                    );
                ";
                cmd.ExecuteNonQuery();

                // Mevcut veritabanı varsa eksik sütunları ekle ve eski Türkçe değerleri İngilizceye çevir
                TryExecute(conn, "ALTER TABLE Owners ADD COLUMN Username TEXT;");
                TryExecute(conn, "ALTER TABLE Owners ADD COLUMN Password TEXT;");
                TryExecute(conn, "CREATE UNIQUE INDEX IF NOT EXISTS idx_owners_username ON Owners(Username);");

                TryExecute(conn, "UPDATE Users SET FullName = 'System Administrator' WHERE Username = 'admin';");
                TryExecute(conn, "UPDATE Users SET FullName = 'Dr. Ahmet Yilmaz', Role = 'Veterinarian' WHERE Username = 'vet';");
                TryExecute(conn, "UPDATE Users SET Role = 'Veterinarian' WHERE Role = 'Veteriner';");
                TryExecute(conn, "UPDATE Appointments SET Status = 'Pending' WHERE Status = 'Bekliyor';");
                TryExecute(conn, "UPDATE Appointments SET Status = 'Completed' WHERE Status = 'Tamamlandı';");
                TryExecute(conn, "UPDATE Appointments SET Status = 'Cancelled' WHERE Status = 'İptal';");

                // Varsayılan Staff hesapları
                cmd.CommandText = "SELECT COUNT(*) FROM Users;";
                long userCount = (long)(cmd.ExecuteScalar() ?? 0);
                if (userCount == 0)
                {
                    cmd.CommandText = @"
                        INSERT INTO Users (FullName, Username, Password, Role, CreatedAt)
                        VALUES 
                        ('System Administrator', 'admin', '1234', 'Admin', @now),
                        ('Dr. Ahmet Yilmaz', 'vet', '1234', 'Veterinarian', @now);
                    ";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@now", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }

                // Varsayılan demo Müşteri ve Hasta kaydı
                cmd.CommandText = "SELECT COUNT(*) FROM Owners WHERE Username = 'customer';";
                long custCount = (long)(cmd.ExecuteScalar() ?? 0);
                if (custCount == 0)
                {
                    cmd.CommandText = @"
                        INSERT INTO Owners (FullName, Phone, Email, Address, Username, Password, CreatedAt)
                        VALUES ('John Doe', '555-0199', 'john@vetlife.com', 'Central Street No: 14', 'customer', '1234', @now);
                        SELECT last_insert_rowid();
                    ";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@now", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    long ownerId = (long)(cmd.ExecuteScalar() ?? 0);

                    if (ownerId > 0)
                    {
                        cmd.CommandText = @"
                            INSERT INTO Pets (OwnerId, Name, Species, Breed, Age, ChipNumber, CreatedAt)
                            VALUES (@ownerId, 'Max', 'Dog', 'Golden Retriever', 3, 'TR-9042', @now);
                        ";
                        cmd.Parameters.AddWithValue("@ownerId", ownerId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Critical Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void TryExecute(SqliteConnection conn, string sql)
        {
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
            catch
            {
                // Sütun zaten varsa sessizce geç
            }
        }
    }
}