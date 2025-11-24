using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentCoursesApp.Data.Models
{
    public class Student
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Student name is required")]
        [StringLength(100, ErrorMessage = "Name too long")]
        public string Name { get; set; } = string.Empty; 
        
        public List<Enrollment> Enrollments { get; set; } = new();
    }
}