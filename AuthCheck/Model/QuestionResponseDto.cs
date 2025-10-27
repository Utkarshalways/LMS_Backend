namespace AuthCheck.Model
{
    public class QuestionResponseDto
    {
        public int QuestionId { get; set; }
        public string Text { get; set; }
        public List<OptionResponseDto> Options { get; set; }
    }
}
