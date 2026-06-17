using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace WpfApp1
{
    public class TourRepository
    {
        public List<Tour> GetAll()
        {
            var list = new List<Tour>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Tours";
                using (var cmd = new SQLiteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Tour
                        {
                            TourId = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Country = reader.GetString(2),
                            Description = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Price = reader.GetDouble(4),
                            DateStart = reader.GetString(5),
                            DateEnd = reader.GetString(6),
                            Hotel = reader.IsDBNull(7) ? "" : reader.GetString(7),
                            SeatsTotal = reader.GetInt32(8),
                            SeatsLeft = reader.GetInt32(9)
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Tour tour)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Tours 
                    (Title, Country, Description, Price, DateStart, DateEnd, Hotel, SeatsTotal, SeatsLeft)
                    VALUES (@title, @country, @desc, @price, @start, @end, @hotel, @total, @left)";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@title", tour.Title);
                    cmd.Parameters.AddWithValue("@country", tour.Country);
                    cmd.Parameters.AddWithValue("@desc", tour.Description);
                    cmd.Parameters.AddWithValue("@price", tour.Price);
                    cmd.Parameters.AddWithValue("@start", tour.DateStart);
                    cmd.Parameters.AddWithValue("@end", tour.DateEnd);
                    cmd.Parameters.AddWithValue("@hotel", tour.Hotel);
                    cmd.Parameters.AddWithValue("@total", tour.SeatsTotal);
                    cmd.Parameters.AddWithValue("@left", tour.SeatsLeft);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Tour tour)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE Tours SET 
                    Title=@title, Country=@country, Description=@desc,
                    Price=@price, DateStart=@start, DateEnd=@end,
                    Hotel=@hotel, SeatsTotal=@total, SeatsLeft=@left
                    WHERE TourId=@id";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@title", tour.Title);
                    cmd.Parameters.AddWithValue("@country", tour.Country);
                    cmd.Parameters.AddWithValue("@desc", tour.Description);
                    cmd.Parameters.AddWithValue("@price", tour.Price);
                    cmd.Parameters.AddWithValue("@start", tour.DateStart);
                    cmd.Parameters.AddWithValue("@end", tour.DateEnd);
                    cmd.Parameters.AddWithValue("@hotel", tour.Hotel);
                    cmd.Parameters.AddWithValue("@total", tour.SeatsTotal);
                    cmd.Parameters.AddWithValue("@left", tour.SeatsLeft);
                    cmd.Parameters.AddWithValue("@id", tour.TourId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int tourId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = "DELETE FROM Tours WHERE TourId=@id";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", tourId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
