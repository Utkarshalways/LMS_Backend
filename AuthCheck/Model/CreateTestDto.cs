namespace AuthCheck.Model
{
    public class CreateTestDto
    {
        public string Title { get; set; }
        public List<int> QuestionIds { get; set; }

        public int CourseId { get; set; }
    }
}
