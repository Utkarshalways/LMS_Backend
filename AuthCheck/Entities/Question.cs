using AuthCheck.Model;

namespace AuthCheck.Entities
{
    public class Question
    {
        public int QuestionId { get; set; }
        public string Text { get; set; }
        public string AnswerKey { get; set; }
        public ICollection<Option> Options { get; set; } = new List<Option>();
    }
}
