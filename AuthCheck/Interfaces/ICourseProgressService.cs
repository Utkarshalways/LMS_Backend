using AuthCheck.Model;

namespace AuthCheck.Interfaces
{
    public interface ICourseProgressService
    {
        Task<CourseProgressDto> GetProgressForUserCourseAsync(Guid userId, long courseId);
        Task<List<CourseProgressDto>> GetProgressForCourseAllUsersAsync(long courseId); 
        Task<List<CourseProgressDto>> GetAllProgressForUserAsync(Guid userId);

    }
}
