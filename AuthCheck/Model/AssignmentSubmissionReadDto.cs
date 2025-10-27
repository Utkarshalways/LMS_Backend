namespace AuthCheck.Model
{
    public class AssignmentSubmissionReadDto
    {
        public long SubmissionId { get; set; }
        public long AssignmentId { get; set; }
        public Guid UserId { get; set; }
        public string Content { get; set; }
        public DateTime SubmittedAt { get; set; }
        public decimal? Grade { get; set; }
        public string Feedback { get; set; }
    }
}
