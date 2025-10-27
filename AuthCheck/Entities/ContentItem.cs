namespace AuthCheck.Entities
{
    public class ContentItem
    {
        public long ContentItemId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public long ModuleId { get; set; }

        public Module Module { get; set; }
    }
}
