using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace GradesLayered
{
    public class GradeRepository
    {
        const string Cs = @"Server=(localdb)\MSSQLLocalDB;Database=GradesLayerDb;Integrated Security=True;TrustServerCertificate=True";

        static SqlCommand Command(SqlConnection con, string sql, (string, object)[] args)
        {
            var cmd = new SqlCommand(sql, con);
            foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value);
            return cmd;
        }
        static DataTable Query(string sql)
        {
            using var con = new SqlConnection(Cs);
            var table = new DataTable();
            new SqlDataAdapter(sql, con).Fill(table);
            return table;
        }
        static object Scalar(string sql, params (string, object)[] args)
        {
            using var con = new SqlConnection(Cs);
            con.Open();
            using var cmd = Command(con, sql, args);
            return cmd.ExecuteScalar();
        }
        static void Execute(string sql, params (string, object)[] args)
        {
            using var con = new SqlConnection(Cs);
            con.Open();
            using var cmd = Command(con, sql, args);
            cmd.ExecuteNonQuery();
        }

        public DataTable GetStudents() => Query("SELECT Id, Name FROM Students ORDER BY Name");
        public DataTable GetCourses() => Query("SELECT Id, Name FROM Courses ORDER BY Name");

        public DataTable GetAllWithDetails() => Query(
            @"SELECT g.Id AS GradeId, g.StudentId, g.CourseId,
                     s.Name AS [Tələbə], c.Name AS [Fənn], g.Score AS [Qiymət]
              FROM Grades g
              INNER JOIN Students s ON s.Id = g.StudentId
              INNER JOIN Courses c ON c.Id = g.CourseId");

        public double? GetAverageByStudent(int studentId)
        {
            object result = Scalar("SELECT AVG(Score * 1.0) FROM Grades WHERE StudentId = @s",
                                   ("@s", studentId));
            return result == DBNull.Value ? null : Convert.ToDouble(result);
        }

        public bool Exists(int studentId, int courseId, int excludeId) =>
            (int)Scalar("SELECT COUNT(*) FROM Grades WHERE StudentId=@s AND CourseId=@c AND Id<>@id",
                        ("@s", studentId), ("@c", courseId), ("@id", excludeId)) > 0;

        public void Add(int studentId, int courseId, int score) =>
            Execute("INSERT INTO Grades (StudentId, CourseId, Score) VALUES (@s, @c, @score)",
                    ("@s", studentId), ("@c", courseId), ("@score", score));

        public void Update(int id, int studentId, int courseId, int score) =>
            Execute("UPDATE Grades SET StudentId=@s, CourseId=@c, Score=@score WHERE Id=@id",
                    ("@s", studentId), ("@c", courseId), ("@score", score), ("@id", id));

        public void Delete(int id) => Execute("DELETE FROM Grades WHERE Id=@id", ("@id", id));
    }
}