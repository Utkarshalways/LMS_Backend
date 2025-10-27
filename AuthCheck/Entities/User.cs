namespace AuthCheck.Entities
{
    public class User
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;


        public List<UserRole> UserRoles { get; set; }
        public List<Enrollment> Enrollments { get; set; }
        public List<AssignmentSubmission> AssignmentSubmissions { get; set; }
        public List<ProgressEvent> ProgressEvents { get; set; }
    }
}
