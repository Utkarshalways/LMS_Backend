using AuthCheck.Data;
using AuthCheck.Entities;
using AuthCheck.Enums;
using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Services
{
    public class AssignmentSubmissionService : IAssignmentSubmissionService
    {
        private readonly MyDbContext _context;
        private readonly IProgressEventService _progressEventService;
        private readonly ICourseProgressService _courseProgressService;

        public AssignmentSubmissionService(
            MyDbContext context,
            IProgressEventService progressEventService,
            ICourseProgressService courseProgressService)
        {
            _context = context;
            _progressEventService = progressEventService;
            _courseProgressService = courseProgressService;
        }

        public async Task<AssignmentSubmissionReadDto> CreateSubmissionAsync(AssignmentSubmissionCreateDto dto)
        {
            var entity = new AssignmentSubmission
            {
                AssignmentId = dto.AssignmentId,
                UserId = dto.UserId,
                Content = dto.Content,
                SubmittedAt = DateTime.UtcNow
            };
            _context.AssignmentSubmissions.Add(entity);
            await _context.SaveChangesAsync();

            // --- Derive ModuleId and CourseId via Assignment ---
            var assignment = await _context.Assignments
                .Include(a => a.Module)
                .FirstOrDefaultAsync(a => a.AssignmentId == dto.AssignmentId);
            if (assignment == null) throw new Exception("Assignment not found");

            var moduleId = assignment.ModuleId;
            var courseId = assignment.Module.CourseId;

            // Always log a "Submitted" event for the module (use enums, not strings)
            await _progressEventService.CreateProgressEventAsync(new ProgressEventDto
            {
                UserId = dto.UserId,
                ModuleId = moduleId,
                EventType = ProgressEventType.Submitted,
                EventTime = DateTime.UtcNow
            });

            // Now check for module completion and (if needed) log "Completed"
            var assignmentIds = await _context.Assignments
                .Where(a => a.ModuleId == moduleId)
                .Select(a => a.AssignmentId)
                .ToListAsync();

            var userSubmittedIds = await _context.AssignmentSubmissions
                .Where(s => s.UserId == dto.UserId && assignmentIds.Contains(s.AssignmentId))
                .Select(s => s.AssignmentId)
                .Distinct()
                .ToListAsync();

            if (assignmentIds.Count > 0 && assignmentIds.All(id => userSubmittedIds.Contains(id)))
            {
                var alreadyCompleted = await _context.ProgressEvents.AnyAsync(e =>
                    e.UserId == dto.UserId && e.ModuleId == moduleId && e.EventType == ProgressEventType.Completed);
                if (!alreadyCompleted)
                {
                    await _progressEventService.CreateProgressEventAsync(new ProgressEventDto
                    {
                        UserId = dto.UserId,
                        ModuleId = moduleId,
                        EventType = ProgressEventType.Completed,
                        EventTime = DateTime.UtcNow
                    });
                }
            }

            var courseProgress = await _context.CourseProgresses
                .FirstOrDefaultAsync(cp => cp.UserId == dto.UserId && cp.CourseId == courseId);

            // Calculate both percents
            double percentCompleted = await CalculateCompletedPercentForUserAsync(dto.UserId, courseId);
            double percentSubmitted = await CalculateSubmittedPercentForUserAsync(dto.UserId, courseId);

            if (courseProgress == null)
            {
                courseProgress = new CourseProgress
                {
                    UserId = dto.UserId,
                    CourseId = courseId,
                    Status = percentCompleted == 100 ? CourseProgressStatus.Completed : CourseProgressStatus.InProgress,
                    CurrentModuleId = moduleId,
                    LastProgressTime = DateTime.UtcNow,
                    PercentComplete = percentCompleted,
                    PercentSubmitted = percentSubmitted // add this property to CourseProgress if not present!
                };
                _context.CourseProgresses.Add(courseProgress);
            }
            else
            {
                courseProgress.Status = percentCompleted == 100 ? CourseProgressStatus.Completed : CourseProgressStatus.InProgress;
                courseProgress.CurrentModuleId = moduleId;
                courseProgress.LastProgressTime = DateTime.UtcNow;
                courseProgress.PercentComplete = percentCompleted;
                courseProgress.PercentSubmitted = percentSubmitted; // add this property to CourseProgress if not present!
            }
            await _context.SaveChangesAsync();

            return new AssignmentSubmissionReadDto
            {
                SubmissionId = entity.SubmissionId,
                AssignmentId = entity.AssignmentId,
                UserId = entity.UserId,
                Content = entity.Content,
                SubmittedAt = entity.SubmittedAt,
                Grade = entity.Grade,
                Feedback = entity.Feedback
            };
        }

        private async Task<double> CalculateCompletedPercentForUserAsync(Guid userId, long courseId)
        {
            var totalModules = await _context.Modules.CountAsync(m => m.CourseId == courseId);
            var finishedModuleIds = await _context.ProgressEvents
                .Where(e => e.UserId == userId && e.Module.CourseId == courseId && e.EventType == ProgressEventType.Completed)
                .Select(e => e.ModuleId)
                .Distinct()
                .CountAsync();

            if (totalModules == 0) return 0;
            return (double)finishedModuleIds / totalModules * 100;
        }

        private async Task<double> CalculateSubmittedPercentForUserAsync(Guid userId, long courseId)
        {
            var totalModules = await _context.Modules.CountAsync(m => m.CourseId == courseId);
            var submittedModuleIds = await _context.ProgressEvents
                .Where(e => e.UserId == userId && e.Module.CourseId == courseId && e.EventType == ProgressEventType.Submitted)
                .Select(e => e.ModuleId)
                .Distinct()
                .CountAsync();

            if (totalModules == 0) return 0;
            return (double)submittedModuleIds / totalModules * 100;
        }

        // --- The rest of your methods are unchanged ---

        public async Task<AssignmentSubmissionReadDto?> GetSubmissionAsync(long id)
        {
            var entity = await _context.AssignmentSubmissions.FindAsync(id);
            if (entity == null) return null;

            return new AssignmentSubmissionReadDto
            {
                SubmissionId = entity.SubmissionId,
                AssignmentId = entity.AssignmentId,
                UserId = entity.UserId,
                Content = entity.Content,
                SubmittedAt = entity.SubmittedAt,
                Grade = entity.Grade,
                Feedback = entity.Feedback
            };
        }

        public async Task<IEnumerable<AssignmentSubmissionReadDto>> GetByAssignmentAsync(long assignmentId)
        {
            var items = await _context.AssignmentSubmissions
                .Where(x => x.AssignmentId == assignmentId)
                .ToListAsync();

            return items.Select(entity => new AssignmentSubmissionReadDto
            {
                SubmissionId = entity.SubmissionId,
                AssignmentId = entity.AssignmentId,
                UserId = entity.UserId,
                Content = entity.Content,
                SubmittedAt = entity.SubmittedAt,
                Grade = entity.Grade,
                Feedback = entity.Feedback
            });
        }

        public async Task<IEnumerable<AssignmentSubmissionReadDto>> GetByUserAsync(Guid userId)
        {
            var items = await _context.AssignmentSubmissions
                .Where(x => x.UserId == userId)
                .ToListAsync();

            return items.Select(entity => new AssignmentSubmissionReadDto
            {
                SubmissionId = entity.SubmissionId,
                AssignmentId = entity.AssignmentId,
                UserId = entity.UserId,
                Content = entity.Content,
                SubmittedAt = entity.SubmittedAt,
                Grade = entity.Grade,
                Feedback = entity.Feedback
            });
        }

        public async Task<AssignmentSubmissionReadDto?> UpdateSubmissionAsync(AssignmentSubmissionUpdateDto dto)
        {
            var entity = await _context.AssignmentSubmissions.FindAsync(dto.SubmissionId);
            if (entity == null) return null;

            entity.Content = dto.Content;
            await _context.SaveChangesAsync();

            return new AssignmentSubmissionReadDto
            {
                SubmissionId = entity.SubmissionId,
                AssignmentId = entity.AssignmentId,
                UserId = entity.UserId,
                Content = entity.Content,
                SubmittedAt = entity.SubmittedAt,
                Grade = entity.Grade,
                Feedback = entity.Feedback
            };
        }

        public async Task<AssignmentSubmissionReadDto?> GradeSubmissionAsync(GradeUpdateDto dto)
        {
            var entity = await _context.AssignmentSubmissions.FindAsync(dto.SubmissionId);
            if (entity == null) return null;

            entity.Grade = dto.Grade;
            entity.Feedback = dto.Feedback;
            await _context.SaveChangesAsync();

            return new AssignmentSubmissionReadDto
            {
                SubmissionId = entity.SubmissionId,
                AssignmentId = entity.AssignmentId,
                UserId = entity.UserId,
                Content = entity.Content,
                SubmittedAt = entity.SubmittedAt,
                Grade = entity.Grade,
                Feedback = entity.Feedback
            };
        }

        public async Task<bool> DeleteSubmissionAsync(long id)
        {
            var entity = await _context.AssignmentSubmissions.FindAsync(id);
            if (entity == null) return false;

            var userId = entity.UserId;
            var assignmentId = entity.AssignmentId;

            // Get assignment, module, course
            var assignment = await _context.Assignments.Include(a => a.Module)
                .FirstOrDefaultAsync(a => a.AssignmentId == assignmentId);
            if (assignment == null) return false;
            var moduleId = assignment.ModuleId;
            var courseId = assignment.Module.CourseId;

            _context.AssignmentSubmissions.Remove(entity);
            await _context.SaveChangesAsync();

            // Find all assignmentIds for the module
            var moduleAssignmentIds = await _context.Assignments
                .Where(a => a.ModuleId == moduleId)
                .Select(a => a.AssignmentId)
                .ToListAsync();

            // Find which assignments user still has submitted in this module
            var userSubmittedIds = await _context.AssignmentSubmissions
                .Where(s => s.UserId == userId && moduleAssignmentIds.Contains(s.AssignmentId))
                .Select(s => s.AssignmentId)
                .ToListAsync();

            // Update ProgressEvents accordingly
            var submittedEvent = await _context.ProgressEvents
                .FirstOrDefaultAsync(e => e.UserId == userId && e.ModuleId == moduleId && e.EventType == ProgressEventType.Submitted);

            var completedEvent = await _context.ProgressEvents
                .FirstOrDefaultAsync(e => e.UserId == userId && e.ModuleId == moduleId && e.EventType == ProgressEventType.Completed);

            if (userSubmittedIds.Count == 0)
            {
                // No submissions left: remove both progress events if exist
                if (submittedEvent != null) _context.ProgressEvents.Remove(submittedEvent);
                if (completedEvent != null) _context.ProgressEvents.Remove(completedEvent);
            }
            else if (userSubmittedIds.Count < moduleAssignmentIds.Count)
            {
                // Some but not all assignments submitted: only keep "Submitted" event
                if (completedEvent != null) _context.ProgressEvents.Remove(completedEvent);
                if (submittedEvent == null)
                {
                    _context.ProgressEvents.Add(new ProgressEvent
                    {
                        UserId = userId,
                        ModuleId = moduleId,
                        EventType = ProgressEventType.Submitted,
                        EventTime = DateTime.UtcNow
                    });
                }
            }
            // else (all assignments still submitted): state unchanged

            await _context.SaveChangesAsync();

            // Recalculate course progress for user
            var courseProgress = await _context.CourseProgresses
                .FirstOrDefaultAsync(cp => cp.UserId == userId && cp.CourseId == courseId);

            double percentCompleted = await CalculateCompletedPercentForUserAsync(userId, courseId);
            double percentSubmitted = await CalculateSubmittedPercentForUserAsync(userId, courseId);

            if (courseProgress != null)
            {
                courseProgress.Status = percentCompleted == 100 ? CourseProgressStatus.Completed : CourseProgressStatus.InProgress;
                courseProgress.PercentComplete = percentCompleted;
                courseProgress.PercentSubmitted = percentSubmitted;
                courseProgress.LastProgressTime = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            return true;
        }

    }
}
