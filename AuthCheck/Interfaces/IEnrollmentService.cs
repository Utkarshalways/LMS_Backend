using AuthCheck.Entities;
using AuthCheck.Model;

namespace AuthCheck.Interfaces
{
    public interface IEnrollmentService
    {
        Task<EnrollmentReadDto> CreateAsync(EnrollmentCreateDto dto);
        Task<EnrollmentReadDto?> GetByIdAsync(long id);
        Task<IEnumerable<EnrollmentReadDto>> GetByCourseAsync(long courseId);
        Task<IEnumerable<EnrollmentReadDto>> GetByUserAsync(Guid userId);
        Task<List<EnrollmentReadDto>> GetPendingRequestsForInstructorAsync(string instructorUserName);
        Task<List<EnrollmentReadDto>> GetAllPendingRequestsAsync();
        Task<EnrollmentReadDto?> UpdateAsync(EnrollmentUpdateDto dto);
        Task<bool> DeleteAsync(long id);

    }
}
