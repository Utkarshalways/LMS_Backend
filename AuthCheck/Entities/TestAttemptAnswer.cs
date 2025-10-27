using AuthCheck.Model;

namespace AuthCheck.Entities
{
    public class TestAttemptAnswer
    {

      
            public int TestAttemptAnswerId { get; set; }
            public int TestAttemptId { get; set; }
            public TestAttempt TestAttempt { get; set; }
            public int QuestionId { get; set; }
            public int OptionId { get; set; }
        
    }
}
