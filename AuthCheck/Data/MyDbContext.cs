using AuthCheck.Entities;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;
using AuthCheck.Entities;

namespace AuthCheck.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions< MyDbContext> options) : base(options) { }
        

        public DbSet<User> Users { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Option> Options { get; set; }
        public DbSet<TestQuestion> TestQuestions { get; set; }
        public DbSet<TestAttempt> TestAttempts { get; set; }
        public DbSet<TestAttemptAnswer> TestAttemptAnswers { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UsersRoles { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<ContentItem> ContentItems { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<AssignmentSubmission> AssignmentSubmissions { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<ProgressEvent> ProgressEvents { get; set; }
        public DbSet<CourseProgress> CourseProgresses { get; set; } 


        protected override void OnModelCreating(ModelBuilder modelBuilder) {

            modelBuilder.Entity<UserRole>()
       .HasKey(ur => new { ur.UserId, ur.RoleId });

            // Optional: Set up relationships
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany()
                .HasForeignKey(ur => ur.UserId);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany()
                .HasForeignKey(ur => ur.RoleId);

            modelBuilder.Entity<TestQuestion>().HasKey(tq => new { tq.TestId, tq.QuestionId });

            modelBuilder.Entity<Module>()
            .HasOne(m => m.Course)
            .WithMany(c => c.Modules)
            .HasForeignKey(m => m.CourseId);

            modelBuilder.Entity<Assignment>()
    .HasOne(a => a.Module)
    .WithMany(m => m.Assignments)
    .HasForeignKey(a => a.ModuleId);


            modelBuilder.Entity<Test>()
                .HasOne(t => t.Course)
                .WithMany(c => c.Tests)
                .HasForeignKey(t => t.CourseId);

            modelBuilder.Entity<ContentItem>()
                .HasOne(ci => ci.Module)
                .WithMany(m => m.ContentItems)
                .HasForeignKey(ci => ci.ModuleId);

            modelBuilder.Entity<AssignmentSubmission>()
            .HasKey(a => a.SubmissionId);

            modelBuilder.Entity<AssignmentSubmission>()
                .HasOne(s => s.Assignment)
                .WithMany(a => a.Submissions)
                .HasForeignKey(s => s.AssignmentId);

            modelBuilder.Entity<TestAttempt>()
                .HasOne(a => a.Test)
                .WithMany(t => t.Attempts)
                .HasForeignKey(a => a.TestId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);

            modelBuilder.Entity<ProgressEvent>()
         .Property(e => e.EventType)
         .HasConversion<string>();

            modelBuilder.Entity<CourseProgress>()
       .Property(cp => cp.Status)
       .HasConversion<string>();

            modelBuilder.Entity<CourseProgress>()
    .HasOne(cp => cp.CurrentModule)
    .WithMany()
    .HasForeignKey(cp => cp.CurrentModuleId)
    .OnDelete(DeleteBehavior.Restrict);

        }
    }   
}
