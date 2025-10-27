namespace AuthCheck.Entities
{
    public class Assignment
    {
        public long AssignmentId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public long CourseId { get; set; }
        public Course Course { get; set; }
        public List<AssignmentSubmission> Submissions { get; set; }
    }
}
