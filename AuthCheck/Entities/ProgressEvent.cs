using AuthCheck.Enums;

namespace AuthCheck.Entities
{
    public class ProgressEvent
    {
        public long ProgressEventId { get; set; }
        public Guid UserId { get; set; }
        public long ModuleId { get; set; }
        public ProgressEventType EventType { get; set; }
        public DateTime EventTime { get; set; }
        public User User { get; set; }
        public Module Module { get; set; }
    }
}
