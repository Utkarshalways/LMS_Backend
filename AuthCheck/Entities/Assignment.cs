namespace AuthCheck.Entities
{
    public class Assignment
    {
        public long AssignmentId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public long ModuleId { get; set; }   
        public Module Module { get; set; }
        public List<AssignmentSubmission> Submissions { get; set; }
    }
}
