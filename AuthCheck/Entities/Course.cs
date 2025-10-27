using System.Reflection;

namespace AuthCheck.Entities
{
    public class Course
    {
        public long CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsPublished { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<Module> Modules { get; set; }
        public List<Assignment> Assignments { get; set; }
        public List<Test> Tests { get; set; }
        public List<Enrollment> Enrollments { get; set; }
    }

}
