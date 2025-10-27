namespace AuthCheck.Model
{
    public class GradeUpdateDto
    {
        public long SubmissionId { get; set; }
        public decimal Grade { get; set; }
        public string Feedback { get; set; }
    }
}
