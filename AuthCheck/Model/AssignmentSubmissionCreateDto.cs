namespace AuthCheck.Model
{
    public class AssignmentSubmissionCreateDto
    {
        public long AssignmentId { get; set; }
        public Guid UserId { get; set; }
        public string Content { get; set; } = string.Empty;
        public long ModuleId { get; set; }
        public long CourseId { get; set; }

    }
}
