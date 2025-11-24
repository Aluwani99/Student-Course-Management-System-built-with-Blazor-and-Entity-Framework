using Microsoft.EntityFrameworkCore;
using StudentCoursesApp.Data;
using StudentCoursesApp.Data.Models;

namespace StudentCoursesApp.Services
{
    public class StudentService
    {
        private readonly ApplicationDbContext _context;

        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Student operations
        public async Task<List<Student>> GetStudentsAsync()
        {
            return await _context.Students
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .ToListAsync();
        }

        public async Task AddStudentAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteStudentAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
        }

        // Course operations
        public async Task<List<Course>> GetCoursesWithStudentsAsync()
        {
            return await _context.Courses
                .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
                .ToListAsync();
        }

        // Grade calculation
        public double CalculateAverageGrade(List<Enrollment> enrollments)
        {
            var gradeValues = new Dictionary<string, double>
            {
                ["A"] = 4.0, ["A-"] = 3.7, ["B+"] = 3.3, ["B"] = 3.0,
                ["B-"] = 2.7, ["C+"] = 2.3, ["C"] = 2.0, ["C-"] = 1.7,
                ["D+"] = 1.3, ["D"] = 1.0, ["F"] = 0.0
            };

            var validGrades = enrollments
                .Where(e => gradeValues.ContainsKey(e.Grade))
                .ToList();

            if (!validGrades.Any()) return 0;

            return validGrades.Average(e => gradeValues[e.Grade]);
        }
    }
}