using AuthCheck.Data;
using AuthCheck.Entities;
using AuthCheck.Enums;
using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.EntityFrameworkCore;

public class ProgressEventService : IProgressEventService
{
    private readonly MyDbContext context;

    public ProgressEventService(MyDbContext context)
    {
        this.context = context;
    }

    // All events for a user (across courses/modules)
    public async Task<List<ProgressEventDto>> GetEventsForUserAsync(Guid userId)
    {
        return await context.ProgressEvents
            .Include(e => e.Module)
            .Include(e => e.Module.Course)
            .Where(e => e.UserId == userId)
            .Select(e => new ProgressEventDto
            {
                ProgressEventId = e.ProgressEventId,
                UserId = e.UserId,
                CourseId = e.Module.Course.CourseId,
                ModuleId = e.ModuleId,
                EventType = e.EventType.ToString(),
                EventTime = e.EventTime,
                ModuleName = e.Module.Title,
                CourseName = e.Module.Course.Title
            })
            .ToListAsync();
    }

    // All events for a course (admin/instructor)
    public async Task<List<ProgressEventDto>> GetEventsForCourseAsync(long courseId)
    {
        return await context.ProgressEvents
            .Include(e => e.Module).Include(e => e.User)
            .Where(e => e.Module.CourseId == courseId)
            .Select(e => new ProgressEventDto
            {
                ProgressEventId = e.ProgressEventId,
                UserId = e.UserId,
                CourseId = courseId,
                ModuleId = e.ModuleId,
                EventType = e.EventType.ToString(),
                EventTime = e.EventTime,
                ModuleName = e.Module.Title,
                CourseName = e.Module.Course.Title
            }).ToListAsync();
    }

    // Events for a module for a given user
    public async Task<List<ProgressEventDto>> GetEventsForModuleAsync(long moduleId, Guid userId)
    {
        return await context.ProgressEvents
            .Include(e => e.Module)
            .Where(e => e.ModuleId == moduleId && e.UserId == userId)
            .Select(e => new ProgressEventDto
            {
                ProgressEventId = e.ProgressEventId,
                UserId = e.UserId,
                CourseId = e.Module.CourseId,
                ModuleId = moduleId,
                EventType = e.EventType.ToString(),
                EventTime = e.EventTime,
                ModuleName = e.Module.Title,
                CourseName = e.Module.Course.Title
            }).ToListAsync();
    }

    // Create an event (called when they complete something)
    public async Task CreateProgressEventAsync(ProgressEventDto dto)
    {

        if (!Enum.TryParse<ProgressEventType>(dto.EventType, out var eventTypeEnum))
        {
            // Optionally: handle invalid string (log, throw, return error)
            eventTypeEnum = ProgressEventType.NotStarted; // Default fallback
        }
        var entity = new ProgressEvent
        {
            UserId = dto.UserId,
            ModuleId = dto.ModuleId,
            EventType = eventTypeEnum,
            EventTime = dto.EventTime
            // You may want to set CourseId if it is a direct relation
        };
        context.ProgressEvents.Add(entity);
        await context.SaveChangesAsync();
    }

    // Admin: All events for all users in a course
    public async Task<List<ProgressEventDto>> GetEventsForCourseAllUsersAsync(long courseId)
    {
        return await context.ProgressEvents
            .Include(e => e.Module)
            .Where(e => e.Module.CourseId == courseId)
            .Select(e => new ProgressEventDto
            {
                ProgressEventId = e.ProgressEventId,
                UserId = e.UserId,
                CourseId = courseId,
                ModuleId = e.ModuleId,
                EventType = e.EventType.ToString(),
                EventTime = e.EventTime,
                ModuleName = e.Module.Title,
                CourseName = e.Module.Course.Title
            }).ToListAsync();
    }
}

