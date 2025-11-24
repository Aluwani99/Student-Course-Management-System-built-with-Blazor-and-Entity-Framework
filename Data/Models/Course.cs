using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentCoursesApp.Data.Models
{
    public class Course
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Course title is required")]
        [StringLength(100, ErrorMessage = "Title too long")]
        public string Title { get; set; } = string.Empty; 
        
        public List<Enrollment> Enrollments { get; set; } = new();
    }
}