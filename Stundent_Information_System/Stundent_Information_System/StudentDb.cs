using MySqlConnector;

namespace Stundent_Information_System
{
    public record Student(string Id, string FullName, string Course, string YearLevel, string Email);


    public static class StudentDb
    {
   
        private const string Server   = "localhost";
        private const uint   Port     = 3306;      
        private const string User     = "root";    
        private const string Password = "";        
        private const string Database = "student_info_db";
     

        private static string ServerConnString => new MySqlConnectionStringBuilder
        {
            Server = Server, Port = Port, UserID = User, Password = Password
        }.ConnectionString;

        private static string DbConnString => new MySqlConnectionStringBuilder
        {
            Server = Server, Port = Port, UserID = User, Password = Password, Database = Database
        }.ConnectionString;

        private static MySqlConnection Open()
        {
            var con = new MySqlConnection(DbConnString);
            con.Open();
            return con;
        }

        
        public static void Initialize()
        {
            using (var con = new MySqlConnection(ServerConnString))
            {
                con.Open();
                using var cmd = con.CreateCommand();
                cmd.CommandText = $"CREATE DATABASE IF NOT EXISTS `{Database}`";
                cmd.ExecuteNonQuery();
            }

            using var con2 = Open();
            using var cmd2 = con2.CreateCommand();
            cmd2.CommandText = @"CREATE TABLE IF NOT EXISTS Students (
                StudentID VARCHAR(50)  NOT NULL PRIMARY KEY,
                FullName  VARCHAR(150) NOT NULL,
                Course    VARCHAR(100) NOT NULL,
                YearLevel VARCHAR(10),
                Email     VARCHAR(150))";
            cmd2.ExecuteNonQuery();
        }

        public static List<Student> GetAll(string search = "")
        {
            var list = new List<Student>();
            using var con = Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"SELECT StudentID, FullName, Course, YearLevel, Email FROM Students
                WHERE StudentID LIKE @q OR FullName LIKE @q OR Course LIKE @q OR YearLevel LIKE @q OR Email LIKE @q
                ORDER BY StudentID";
            cmd.Parameters.AddWithValue("@q", "%" + search + "%");
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Student(r.GetString(0), r.GetString(1), r.GetString(2),
                    r.IsDBNull(3) ? "" : r.GetString(3), r.IsDBNull(4) ? "" : r.GetString(4)));
            return list;
        }

        public static bool Exists(string id)
        {
            using var con = Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT 1 FROM Students WHERE StudentID = @id";
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteScalar() != null;
        }

        public static void Insert(Student s)
        {
            using var con = Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "INSERT INTO Students VALUES (@id, @name, @course, @year, @email)";
            Bind(cmd, s);
            cmd.ExecuteNonQuery();
        }

        public static int Update(string originalId, Student s)
        {
            using var con = Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"UPDATE Students SET StudentID=@id, FullName=@name, Course=@course,
                YearLevel=@year, Email=@email WHERE StudentID=@orig";
            Bind(cmd, s);
            cmd.Parameters.AddWithValue("@orig", originalId);
            return cmd.ExecuteNonQuery();
        }

        public static int Delete(string id)
        {
            using var con = Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM Students WHERE StudentID = @id";
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery();
        }

        private static void Bind(MySqlCommand cmd, Student s)
        {
            cmd.Parameters.AddWithValue("@id", s.Id);
            cmd.Parameters.AddWithValue("@name", s.FullName);
            cmd.Parameters.AddWithValue("@course", s.Course);
            cmd.Parameters.AddWithValue("@year", s.YearLevel);
            cmd.Parameters.AddWithValue("@email", s.Email);
        }
    }
}
