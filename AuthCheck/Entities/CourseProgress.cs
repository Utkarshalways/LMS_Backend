using AuthCheck.Enums;

namespace AuthCheck.Entities
{
    

    public class CourseProgress
    {
        public long CourseProgressId { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
        public long CourseId { get; set; }
        public Course Course { get; set; }
        public CourseProgressStatus Status { get; set; }
        public long? CurrentModuleId { get; set; } 
        public Module CurrentModule { get; set; }
        public DateTime LastProgressTime { get; set; } = DateTime.UtcNow;
        public double? PercentComplete { get; set; }
        public double? PercentSubmitted { get; set; }
    }

}
