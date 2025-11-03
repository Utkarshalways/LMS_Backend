using System.Globalization;

namespace AuthCheck.Model
{
    public class TestDto
    {
        public int TestId { get; set; }
        public string Title { get; set; }
        public long CourseId { get; set; }
        public List<TestQuestionDto> TestQuestions { get; set; }
    }
}
