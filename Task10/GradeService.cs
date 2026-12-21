using System;
using System.Data;

namespace GradesLayered
{
    public class GradeService
    {
        readonly GradeRepository repo = new GradeRepository();

        public DataTable GetStudents() => repo.GetStudents();
        public DataTable GetCourses() => repo.GetCourses();
        public DataTable GetGrades() => repo.GetAllWithDetails();
        public double? GetAverage(int studentId) => repo.GetAverageByStudent(studentId);
        public void Delete(int id) => repo.Delete(id);

        public void Add(int studentId, int courseId, int score)
        {
            Validate(studentId, courseId, score, 0);
            repo.Add(studentId, courseId, score);
        }
        public void Update(int id, int studentId, int courseId, int score)
        {
            Validate(studentId, courseId, score, id);
            repo.Update(id, studentId, courseId, score);
        }
        void Validate(int studentId, int courseId, int score, int excludeId)
        {
            if (score < 0 || score > 100)
                throw new ArgumentException("Qiymət 0–100 aralığında olmalıdır.");
            if (repo.Exists(studentId, courseId, excludeId))
                throw new InvalidOperationException("Bu tələbənin bu fəndən artıq qiyməti var.");
        }
    }
}