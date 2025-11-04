using AuthCheck.Entities;
using AuthCheck.Model;

namespace AuthCheck.Interfaces
{
    public interface ICourseService
    {
        Task<List<CourseReadDto>> GetAllCoursesAsync();
        Task<CourseReadDto?> GetCourseByIdAsync(long id);
        Task<CourseReadDto> CreateCourseAsync(CourseCreateDto dto,string userId);
        Task<CourseReadDto?> UpdateCourseAsync(CourseUpdateDto dto);
        Task<bool> DeleteCourseAsync(long id);
        Task<double> GetUserCourseProgressPercent(long courseId, Guid userId);
        Task<List<CourseReadDto>> GetCoursesFiltered(string? search = null);
    }

}
