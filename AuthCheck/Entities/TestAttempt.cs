using AuthCheck.Model;

namespace AuthCheck.Entities
{
    public class TestAttempt
    {

            
            public int TestAttemptId { get; set; }
            public int TestId { get; set; }
            public Test Test { get; set; }
            public string UserId { get; set; }
            public DateTime StartTime { get; set; }
            public DateTime? EndTime { get; set; }
            public int Score { get; set; }
            public ICollection<TestAttemptAnswer> Answers { get; set; }
        

    }
}
