namespace AuthCheck.Entities
{
    public class Module
    {
        public long ModuleId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public long CourseId { get; set; }
        public Course Course { get; set; }
        public List<ContentItem> ContentItems { get; set; }

        public List<Assignment> Assignments { get; set; }
    }
}
