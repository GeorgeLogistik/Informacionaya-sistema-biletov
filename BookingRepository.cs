using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace WpfApp1
{
    public class BookingRepository
    {
        public List<Booking> GetAll()
        {
            var list = new List<Booking>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT b.*, t.Title, u.FullName 
                    FROM Bookings b
                    JOIN Tours t ON b.TourId = t.TourId
                    JOIN Users u ON b.UserId = u.UserId";
                using (var cmd = new SQLiteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Booking
                        {
                            BookingId = reader.GetInt32(0),
                            UserId = reader.GetInt32(1),
                            TourId = reader.GetInt32(2),
                            BookingDate = reader.GetString(3),
                            PeopleCount = reader.GetInt32(4),
                            TotalPrice = reader.GetDouble(5),
                            Status = reader.GetString(6),
                            TourTitle = reader.GetString(7),
                            ClientName = reader.GetString(8)
                        });
                    }
                }
            }
            return list;
        }

        public List<Booking> GetByUser(int userId)
        {
            var list = new List<Booking>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT b.*, t.Title, u.FullName 
                    FROM Bookings b
                    JOIN Tours t ON b.TourId = t.TourId
                    JOIN Users u ON b.UserId = u.UserId
                    WHERE b.UserId = @userId";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Booking
                            {
                                BookingId = reader.GetInt32(0),
                                UserId = reader.GetInt32(1),
                                TourId = reader.GetInt32(2),
                                BookingDate = reader.GetString(3),
                                PeopleCount = reader.GetInt32(4),
                                TotalPrice = reader.GetDouble(5),
                                Status = reader.GetString(6),
                                TourTitle = reader.GetString(7),
                                ClientName = reader.GetString(8)
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void Add(Booking booking)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Bookings 
                    (UserId, TourId, BookingDate, PeopleCount, TotalPrice, Status)
                    VALUES (@userId, @tourId, @date, @people, @price, 'Очікує')";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", booking.UserId);
                    cmd.Parameters.AddWithValue("@tourId", booking.TourId);
                    cmd.Parameters.AddWithValue("@date", booking.BookingDate);
                    cmd.Parameters.AddWithValue("@people", booking.PeopleCount);
                    cmd.Parameters.AddWithValue("@price", booking.TotalPrice);
                    cmd.ExecuteNonQuery();
                }

                // Зменшуємо кількість вільних місць
                string updateSeats = "UPDATE Tours SET SeatsLeft = SeatsLeft - @people WHERE TourId = @tourId";
                using (var cmd = new SQLiteCommand(updateSeats, conn))
                {
                    cmd.Parameters.AddWithValue("@people", booking.PeopleCount);
                    cmd.Parameters.AddWithValue("@tourId", booking.TourId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateStatus(int bookingId, string status)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Bookings SET Status=@status WHERE BookingId=@id";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", bookingId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int bookingId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = "DELETE FROM Bookings WHERE BookingId=@id";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", bookingId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
