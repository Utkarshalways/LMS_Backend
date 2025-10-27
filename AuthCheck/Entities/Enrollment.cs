namespace AuthCheck.Entities
{
    public class Enrollment
    {
        public long EnrollmentId { get; set; }
        public long CourseId { get; set; }
        public Guid UserId { get; set; }
        public string Status { get; set; }

        public Course Course { get; set; }
        public User User { get; set; }
    }
}
