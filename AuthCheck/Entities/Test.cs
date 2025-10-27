using AuthCheck.Model;

namespace AuthCheck.Entities
{
    public class Test
    {   
        public int TestId { get; set; }
        public string Title { get; set; }

        public long CourseId { get; set; }

        public Course Course { get; set; }
        public ICollection<TestQuestion> TestQuestions { get; set; }

        public List<TestAttempt> Attempts { get; set; }
    }
}
