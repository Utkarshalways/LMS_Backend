namespace AuthCheck.Model
{
    public class AttemptDto
    {

        public string UserId { get; set; }
        public List<AttemptAnswerDto> Answers { get; set; }
    }
}
