
using AuthCheck.Enums;

namespace AuthCheck.Model
{
    public class ProgressEventDto
    {
        public long ProgressEventId { get; set; }
        public Guid UserId { get; set; }
        public long CourseId { get; set; }
        public long ModuleId { get; set; }
        public ProgressEventType EventType { get; set; }
        public DateTime EventTime { get; set; }
        public string ModuleName { get; set; }
        public string CourseName { get; set; }
        
    }

    public class CourseProgressDto
    {
        public long CourseProgressId { get; set; }
        public Guid UserId { get; set; }
        public long CourseId { get; set; }
        public string CourseName { get; set; }
        public string Status { get; set; }
        public DateTime LastProgressTime { get; set; }
        public long? CurrentModuleId { get; set; }
        public string CurrentModuleName { get; set; }
        public double? PercentComplete { get; set; }
        public double? PercentSubmitted { get; set; }
        public List<ModuleProgressDto> ModuleProgress { get; set; }
        
    }

    public class ModuleProgressDto
    {
        public long ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string Status { get; set; }
        public DateTime? LastEventTime { get; set; }
       
    }
    
}
