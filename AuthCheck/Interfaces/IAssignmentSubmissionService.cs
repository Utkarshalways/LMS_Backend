using AuthCheck.Model;

namespace AuthCheck.Interfaces
{
    public interface IAssignmentSubmissionService
    {
        Task<AssignmentSubmissionReadDto> CreateSubmissionAsync(AssignmentSubmissionCreateDto dto);
        Task<AssignmentSubmissionReadDto?> GetSubmissionAsync(long id);
        Task<IEnumerable<AssignmentSubmissionReadDto>> GetByAssignmentAsync(long assignmentId);
        Task<IEnumerable<AssignmentSubmissionReadDto>> GetByUserAsync(Guid userId);
        Task<AssignmentSubmissionReadDto?> UpdateSubmissionAsync(AssignmentSubmissionUpdateDto dto);
        Task<AssignmentSubmissionReadDto?> GradeSubmissionAsync(GradeUpdateDto dto);
        Task<bool> DeleteSubmissionAsync(long id);
    }
}
