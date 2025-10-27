using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthCheck.Entities
{
    public class AssignmentSubmission
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // <-- This ensures it's identity/auto-increment!
        public long SubmissionId { get; set; }

        public long AssignmentId { get; set; }
        public Guid UserId { get; set; }
        public string? Status { get; set; } // graded, submitted 
        public DateTime SubmittedAt { get; set; }
        public string Content { get; set; } // Student's answer/file reference
        public decimal? Grade { get; set; }
        public string? Feedback { get; set; }
        public Assignment Assignment { get; set; }
        public User User { get; set; }
    }
}
