using AuthCheck.Model;

namespace AuthCheck.Interfaces
{
    public interface ITestService
    {
        Task<TestResponseDto> CreateTestAsync(CreateTestDto dto);
        Task<QuestionResponseDto> AddQuestionAsync(CreateQuestionDto dto);
        Task<List<TestDto>> GetTestsAsync();
        Task<TestDto?> GetTestAsync(int testId);
        Task<List<QuestionDetailsDto>> GetQuestionsAsync();
        Task<TestAttemptResultDto> AttemptTestAsync(int testId, AttemptDto dto);
        Task<List<TestAttemptDto>> GetTestAttemptsAsync(int testId);
        Task<bool> DeleteTestAsync(int testId);

    }
}
