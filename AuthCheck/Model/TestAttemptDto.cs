namespace AuthCheck.Model
{
    public class TestAttemptDto
    {
        public int TestAttemptId { get; set; }
        public string UserId { get; set; }
        public int Score { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
}
