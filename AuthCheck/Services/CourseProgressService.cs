using AuthCheck.Data;
using AuthCheck.Entities;
using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.EntityFrameworkCore;

public class CourseProgressService : ICourseProgressService
{
    private readonly MyDbContext context;

    public CourseProgressService(MyDbContext context)
    {
        this.context = context;
    }

    // User's progress in a single course
    public async Task<CourseProgressDto> GetProgressForUserCourseAsync(Guid userId, long courseId)
    {
        var cp = await context.CourseProgresses
            .Include(c => c.Course)
            .Include(c => c.CurrentModule)
            .Where(c => c.UserId == userId && c.CourseId == courseId)
            .FirstOrDefaultAsync();

        if (cp == null) return null;

        var modules = await context.Modules.Where(m => m.CourseId == courseId).ToListAsync();

        var moduleProgress = modules.Select(m => {
            var lastEvent = context.ProgressEvents
                .Where(e => e.ModuleId == m.ModuleId && e.UserId == userId)
                .OrderByDescending(e => e.EventTime).FirstOrDefault();
            return new ModuleProgressDto
            {
                ModuleId = m.ModuleId,
                ModuleName = m.Title,
                Status = (lastEvent?.EventType.ToString()) ?? "NotStarted",
                LastEventTime = lastEvent?.EventTime
            };
        }).ToList();

        return new CourseProgressDto
        {
            CourseProgressId = cp.CourseProgressId,
            UserId = cp.UserId,
            CourseId = cp.CourseId,
            CourseName = cp.Course.Title,
            Status = cp.Status.ToString(),
            LastProgressTime = cp.LastProgressTime,
            CurrentModuleId = cp.CurrentModuleId,
            CurrentModuleName = cp.CurrentModule?.Title,
            PercentComplete = cp.PercentComplete,
            ModuleProgress = moduleProgress
        };
    }

    // List progress for all users in a course (admin/instructor)
    public async Task<List<CourseProgressDto>> GetProgressForCourseAllUsersAsync(long courseId)
    {
        var all = await context.CourseProgresses
            .Include(c => c.Course)
            .Include(c => c.CurrentModule)
            .Where(c => c.CourseId == courseId)
            .ToListAsync();

        // Optionally build module statuses for each user (as above)
        var dtos = new List<CourseProgressDto>();
        foreach (var cp in all)
        {
            var modules = await context.Modules.Where(m => m.CourseId == courseId).ToListAsync();
            var moduleProgress = modules.Select(m =>
            {
                var lastEvent = context.ProgressEvents
                    .Where(e => e.ModuleId == m.ModuleId && e.UserId == cp.UserId)
                    .OrderByDescending(e => e.EventTime).FirstOrDefault();
                return new ModuleProgressDto
                {
                    ModuleId = m.ModuleId,
                    ModuleName = m.Title,
                    Status = (lastEvent?.EventType.ToString()) ?? "NotStarted",
                    LastEventTime = lastEvent?.EventTime
                };
            }).ToList();

            dtos.Add(new CourseProgressDto
            {
                CourseProgressId = cp.CourseProgressId,
                UserId = cp.UserId,
                CourseId = cp.CourseId,
                CourseName = cp.Course.Title,
                Status = cp.Status.ToString(),
                LastProgressTime = cp.LastProgressTime,
                CurrentModuleId = cp.CurrentModuleId,
                CurrentModuleName = cp.CurrentModule?.Title,
                PercentComplete = cp.PercentComplete,
                ModuleProgress = moduleProgress
            });
        }
        return dtos;
    }

    // Get all progress records for a user
    public async Task<List<CourseProgressDto>> GetAllProgressForUserAsync(Guid userId)
    {
        var courses = await context.CourseProgresses
            .Include(c => c.Course)
            .Include(c => c.CurrentModule)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        /* ...same logic as above to build DTOs... */
        var dtos = new List<CourseProgressDto>();
        foreach (var cp in courses)
        {
            var modules = await context.Modules.Where(m => m.CourseId == cp.CourseId).ToListAsync();
            var moduleProgress = modules.Select(m =>
            {
                var lastEvent = context.ProgressEvents
                    .Where(e => e.ModuleId == m.ModuleId && e.UserId == cp.UserId)
                    .OrderByDescending(e => e.EventTime).FirstOrDefault();
                return new ModuleProgressDto
                {
                    ModuleId = m.ModuleId,
                    ModuleName = m.Title,
                    Status = (lastEvent?.EventType.ToString()) ?? "NotStarted",
                    LastEventTime = lastEvent?.EventTime
                };
            }).ToList();

            dtos.Add(new CourseProgressDto
            {
                CourseProgressId = cp.CourseProgressId,
                UserId = cp.UserId,
                CourseId = cp.CourseId,
                CourseName = cp.Course.Title,
                Status = cp.Status.ToString(),
                LastProgressTime = cp.LastProgressTime,
                CurrentModuleId = cp.CurrentModuleId,
                CurrentModuleName = cp.CurrentModule?.Title,
                PercentComplete = cp.PercentComplete,
                ModuleProgress = moduleProgress
            });
        }
        return dtos;
    }
}
