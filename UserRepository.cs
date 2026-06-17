using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.SQLite;

namespace WpfApp1
{
    public class UserRepository
    {
        public User Login(string login, string password)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Users WHERE Login=@login AND Password=@password";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserId = reader.GetInt32(0),
                                Login = reader.GetString(1),
                                Password = reader.GetString(2),
                                FullName = reader.GetString(3),
                                Phone = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                Email = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                Role = reader.GetString(6)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool Register(User user)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = "INSERT INTO Users (Login, Password, FullName, Phone, Email, Role) VALUES (@login, @password, @fullname, @phone, @email, 'Client')";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@login", user.Login);
                    cmd.Parameters.AddWithValue("@password", user.Password);
                    cmd.Parameters.AddWithValue("@fullname", user.FullName);
                    cmd.Parameters.AddWithValue("@phone", user.Phone);
                    cmd.Parameters.AddWithValue("@email", user.Email);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
        }

        public System.Collections.Generic.List<User> GetAll()
        {
            var list = new System.Collections.Generic.List<User>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Users";
                using (var cmd = new SQLiteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new User
                        {
                            UserId = reader.GetInt32(0),
                            Login = reader.GetString(1),
                            Password = reader.GetString(2),
                            FullName = reader.GetString(3),
                            Phone = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            Email = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            Role = reader.GetString(6)
                        });
                    }
                }
            }
            return list;
        }

        public void Delete(int userId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = "DELETE FROM Users WHERE UserId=@id";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
