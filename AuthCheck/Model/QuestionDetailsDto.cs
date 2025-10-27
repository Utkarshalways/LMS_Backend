namespace AuthCheck.Model
{
    public class QuestionDetailsDto
    {
        public int QuestionId { get; set; }
        public string Text { get; set; }
        public string AnswerKey { get; set; }
        public List<OptionDetailsDto> Options { get; set; }
    }
}
