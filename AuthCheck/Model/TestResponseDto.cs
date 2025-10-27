namespace AuthCheck.Model
{
    public class TestResponseDto
    {
        public int TestId { get; set; }
        public string Title { get; set; }
        public List<TestQuestionDto> TestQuestions { get; set; }
    }
}
