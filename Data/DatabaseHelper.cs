using System;
using Microsoft.Data.SqlClient;

namespace Rizzort.Data
{
    // Connects to SQL Server Express and creates the database and tables on the first run.
    public static class DatabaseHelper
    {
        public const string DatabaseName = "RizzortDB";

        // The app uses the first server that answers.
        // 1) the demo laptop  2) SQL Server Express on this PC  3) Visual Studio LocalDB
        private static readonly string[] ServerCandidates =
        {
            @"DESKTOP-Q4MSEPV\SQLEXPRESS",
            @".\SQLEXPRESS",
            @"(localdb)\MSSQLLocalDB"
        };

        private const string Tables = @"IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    FullName     NVARCHAR(100) NOT NULL,
    PasswordHash NVARCHAR(200) NOT NULL,
    Salt         NVARCHAR(100) NOT NULL,
    Role         NVARCHAR(30)  NOT NULL DEFAULT 'Staff'
);

IF OBJECT_ID(N'dbo.Bookings', N'U') IS NULL
CREATE TABLE dbo.Bookings (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Reference     NVARCHAR(30)  NOT NULL UNIQUE,
    GuestName     NVARCHAR(100) NOT NULL,
    Email         NVARCHAR(150) NOT NULL,
    Mobile        NVARCHAR(30)  NOT NULL,
    PackageName   NVARCHAR(50)  NOT NULL,
    CottageName   NVARCHAR(50)  NOT NULL,
    Guests        INT           NOT NULL,
    VisitDate     DATE          NOT NULL,
    PackageFee    DECIMAL(10,2) NOT NULL,
    CottageFee    DECIMAL(10,2) NOT NULL,
    Total         DECIMAL(10,2) NOT NULL,
    PaymentMethod NVARCHAR(10)  NOT NULL,
    CreatedAt     DATETIME2     NOT NULL,
    CreatedBy     NVARCHAR(50)  NOT NULL
);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Bookings_VisitDate' AND object_id = OBJECT_ID(N'dbo.Bookings'))
CREATE INDEX IX_Bookings_VisitDate ON dbo.Bookings (VisitDate);";

        private static string serverName;

        // The server the app is connected to (shown in error messages).
        public static string ServerName
        {
            get { return serverName ?? ServerCandidates[0]; }
        }

        private static string BuildConnectionString(string server, string database)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = server,
                InitialCatalog = database,
                IntegratedSecurity = true,        // Windows Authentication, same as SSMS
                TrustServerCertificate = true,
                ConnectTimeout = 5
            };
            return builder.ConnectionString;
        }

        public static SqlConnection OpenConnection()
        {
            var connection = new SqlConnection(BuildConnectionString(ServerName, DatabaseName));
            connection.Open();
            return connection;
        }

        public static void Initialize()
        {
            serverName = FindServerAndCreateDatabase();

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = Tables;
                command.ExecuteNonQuery();
            }

            new UserRepository().EnsureDefaultAdmin();
        }

        // Tries each server in turn and creates RizzortDB if it does not exist yet.
        private static string FindServerAndCreateDatabase()
        {
            Exception lastError = null;

            foreach (string server in ServerCandidates)
            {
                try
                {
                    using (var connection = new SqlConnection(BuildConnectionString(server, "master")))
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        connection.Open();
                        command.CommandText = "IF DB_ID(N'" + DatabaseName + "') IS NULL CREATE DATABASE " + DatabaseName;
                        command.ExecuteNonQuery();
                        return server;
                    }
                }
                catch (SqlException ex)
                {
                    lastError = ex;
                }
            }

            throw new InvalidOperationException(
                "Could not connect to SQL Server.\n\nTried: " + string.Join(", ", ServerCandidates) +
                "\n\nMake sure SQL Server (SQLEXPRESS) is installed and its service is running.\n\n" +
                lastError.Message);
        }
    }
}
