using AuthCheck.Model;

namespace AuthCheck.Interfaces
{
    public interface IProgressEventService
    {
        Task<List<ProgressEventDto>> GetEventsForUserAsync(Guid userId);
        Task<List<ProgressEventDto>> GetEventsForCourseAsync(long courseId);
        Task<List<ProgressEventDto>> GetEventsForModuleAsync(long moduleId, Guid userId);
        Task CreateProgressEventAsync(ProgressEventDto dto);
        Task<List<ProgressEventDto>> GetEventsForCourseAllUsersAsync(long courseId);
    }
}
