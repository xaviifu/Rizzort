using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Rizzort.Models;

namespace Rizzort.Data
{
    // All SQL for the Bookings table lives here (Create, Read, Update, Delete, Search).
    public class BookingRepository : IRepository<Booking>
    {
        private const string Columns =
            "Id, Reference, GuestName, Email, Mobile, PackageName, CottageName, Guests, VisitDate, " +
            "PackageFee, CottageFee, Total, PaymentMethod, CreatedAt, CreatedBy";

        // ---------- Create ----------
        public int Add(Booking booking)
        {
            using (SqlConnection connection = DatabaseHelper.OpenConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    "INSERT INTO dbo.Bookings (Reference, GuestName, Email, Mobile, PackageName, CottageName, Guests, " +
                    "VisitDate, PackageFee, CottageFee, Total, PaymentMethod, CreatedAt, CreatedBy) " +
                    "OUTPUT INSERTED.Id " +
                    "VALUES (@reference, @guestName, @email, @mobile, @packageName, @cottageName, @guests, " +
                    "@visitDate, @packageFee, @cottageFee, @total, @paymentMethod, @createdAt, @createdBy)";
                command.Parameters.AddWithValue("@reference", booking.Reference);
                command.Parameters.AddWithValue("@createdAt", booking.CreatedAt);
                command.Parameters.AddWithValue("@createdBy", booking.CreatedBy);
                AddCommonParameters(command, booking);

                booking.Id = Convert.ToInt32(command.ExecuteScalar());
                return booking.Id;
            }
        }

        // ---------- Read ----------
        public Booking GetById(int id)
        {
            using (SqlConnection connection = DatabaseHelper.OpenConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT " + Columns + " FROM dbo.Bookings WHERE Id = @id";
                command.Parameters.AddWithValue("@id", id);
                List<Booking> found = ReadAll(command);
                return found.Count == 0 ? null : found[0];
            }
        }

        public IList<Booking> GetAll()
        {
            using (SqlConnection connection = DatabaseHelper.OpenConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT " + Columns + " FROM dbo.Bookings ORDER BY VisitDate DESC, Id DESC";
                return ReadAll(command);
            }
        }

        // ---------- Search / history ----------
        // when = "All", "Upcoming" (today onward) or "Past".
        public IList<Booking> Search(string text, string when)
        {
            string like = "%" + Escape((text ?? "").Trim()) + "%";

            using (SqlConnection connection = DatabaseHelper.OpenConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT " + Columns + " FROM dbo.Bookings WHERE (" +
                    "GuestName LIKE @like ESCAPE '\\' OR Reference LIKE @like ESCAPE '\\' OR " +
                    "Email LIKE @like ESCAPE '\\' OR Mobile LIKE @like ESCAPE '\\' OR " +
                    "PackageName LIKE @like ESCAPE '\\' OR CottageName LIKE @like ESCAPE '\\') " +
                    "AND (@when = 'All' OR (@when = 'Upcoming' AND VisitDate >= @today) " +
                    "OR (@when = 'Past' AND VisitDate < @today)) " +
                    "ORDER BY (CASE WHEN @when = 'Upcoming' THEN VisitDate END) ASC, VisitDate DESC, Id DESC";
                command.Parameters.AddWithValue("@like", like);
                command.Parameters.AddWithValue("@when", string.IsNullOrEmpty(when) ? "All" : when);
                command.Parameters.AddWithValue("@today", DateTime.Today);
                return ReadAll(command);
            }
        }

        // Number of visits from today until the given number of days ahead.
        public int CountUpcoming(int days)
        {
            using (SqlConnection connection = DatabaseHelper.OpenConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT COUNT(*) FROM dbo.Bookings WHERE VisitDate >= @from AND VisitDate <= @to";
                command.Parameters.AddWithValue("@from", DateTime.Today);
                command.Parameters.AddWithValue("@to", DateTime.Today.AddDays(days));
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // ---------- Update ----------
        public bool Update(Booking booking)
        {
            using (SqlConnection connection = DatabaseHelper.OpenConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    "UPDATE dbo.Bookings SET GuestName = @guestName, Email = @email, Mobile = @mobile, " +
                    "PackageName = @packageName, CottageName = @cottageName, Guests = @guests, " +
                    "VisitDate = @visitDate, PackageFee = @packageFee, CottageFee = @cottageFee, " +
                    "Total = @total, PaymentMethod = @paymentMethod WHERE Id = @id";
                command.Parameters.AddWithValue("@id", booking.Id);
                AddCommonParameters(command, booking);
                return command.ExecuteNonQuery() > 0;
            }
        }

        // ---------- Delete ----------
        public bool Delete(int id)
        {
            using (SqlConnection connection = DatabaseHelper.OpenConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = "DELETE FROM dbo.Bookings WHERE Id = @id";
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
        }

        // ---------- Helpers ----------
        private static void AddCommonParameters(SqlCommand command, Booking booking)
        {
            command.Parameters.AddWithValue("@guestName", booking.GuestName);
            command.Parameters.AddWithValue("@email", booking.Email);
            command.Parameters.AddWithValue("@mobile", booking.Mobile);
            command.Parameters.AddWithValue("@packageName", booking.Package.Name);
            command.Parameters.AddWithValue("@cottageName", booking.Cottage.Name);
            command.Parameters.AddWithValue("@guests", booking.Guests);
            command.Parameters.AddWithValue("@visitDate", booking.VisitDate);
            command.Parameters.AddWithValue("@packageFee", booking.PackageFee);
            command.Parameters.AddWithValue("@cottageFee", booking.CottageFee);
            command.Parameters.AddWithValue("@total", booking.Total);
            command.Parameters.AddWithValue("@paymentMethod", booking.PaymentMethod);
        }

        private static List<Booking> ReadAll(SqlCommand command)
        {
            var list = new List<Booking>();
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read()) list.Add(Map(reader));
            }
            return list;
        }

        private static Booking Map(SqlDataReader reader)
        {
            return new Booking(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                ResortCatalog.FindPackage(reader.GetString(5)),
                ResortCatalog.FindCottage(reader.GetString(6)),
                reader.GetInt32(7),
                reader.GetDateTime(8),
                reader.GetDecimal(9),
                reader.GetDecimal(10),
                reader.GetString(12),
                reader.GetDateTime(13),
                reader.GetString(14));
        }

        // Makes %, _ and [ behave as normal characters inside LIKE.
        private static string Escape(string text)
        {
            return text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
        }
    }
}
