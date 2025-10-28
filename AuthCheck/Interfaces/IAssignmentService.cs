using AuthCheck.Model;

namespace AuthCheck.Interfaces
{
    public interface IAssignmentService
    {
        Task<AssignmentReadDto> CreateAsync(AssignmentCreateDto dto);
        Task<AssignmentReadDto?> GetByIdAsync(long id);
        Task<IEnumerable<AssignmentReadDto>> GetByCourseAsync(long ModuleId);
        Task<AssignmentReadDto?> UpdateAsync(AssignmentUpdateDto dto);
        Task<bool> DeleteAsync(long id);

    }
}
