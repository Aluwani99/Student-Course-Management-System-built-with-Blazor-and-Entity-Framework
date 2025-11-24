using Microsoft.EntityFrameworkCore;
using StudentCoursesApp.Data.Models;

namespace StudentCoursesApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options) { }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);

            // Seed initial data
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Alice Johnson" },
                new Student { Id = 2, Name = "Bob Smith" },
                new Student { Id = 3, Name = "Charlie Brown" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "Math 101" },
                new Course { Id = 2, Title = "Science 201" },
                new Course { Id = 3, Title = "History 150" }
            );

            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment { Id = 1, StudentId = 1, CourseId = 1, Grade = "A" },
                new Enrollment { Id = 2, StudentId = 2, CourseId = 1, Grade = "B" },
                new Enrollment { Id = 3, StudentId = 1, CourseId = 2, Grade = "A-" },
                new Enrollment { Id = 4, StudentId = 3, CourseId = 3, Grade = "B+" }
            );
        }
    }
}