namespace AuthCheck.Model
{
    public class TestQuestionDto
    {
        public int QuestionId { get; set; }
        public int Position { get; set; }

        public QuestionDto Question { get; set; }
    }
}
