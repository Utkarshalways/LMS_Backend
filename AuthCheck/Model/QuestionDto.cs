namespace AuthCheck.Model
{
    public class QuestionDto
    {
        public int QuestionId { get; set; }
        public string Text { get; set; }
        public List<OptionDto> Options { get; set; }
    }
}
