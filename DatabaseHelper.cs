using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data.SQLite;

namespace WpfApp1
{
    public class DatabaseHelper
    {
        private static string _dbPath = Path.Combine(
            System.AppDomain.CurrentDomain.BaseDirectory, "TravelAgency.db");

        public static SQLiteConnection GetConnection()
        {
            var connection = new SQLiteConnection($"Data Source={_dbPath};Version=3;");
            connection.Open();
            return connection;
        }
    }
}
