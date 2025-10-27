namespace AuthCheck.Model
{
    public class CreateQuestionDto
    {
        public string Text { get; set; }
        public string AnswerKey { get; set; }
        public List<CreateOptionDto> Options { get; set; }
    }
}
