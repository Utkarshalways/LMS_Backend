namespace AuthCheck.Entities
{
    public class ProgressEvent
    {
        public long ProgressEventId { get; set; }
        public Guid UserId { get; set; }
        public long ModuleId { get; set; }
        public string Type { get; set; }
        public string DeviceType { get; set; }

        public User User { get; set; }
        public Module Module { get; set; }
    }
}
