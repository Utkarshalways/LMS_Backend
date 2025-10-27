using AuthCheck.Data;
using AuthCheck.Entities;
using AuthCheck.Model;
using AuthCheck.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Services
{
    public class AssignmentSubmissionService : IAssignmentSubmissionService
    {
        private readonly MyDbContext _context;

        public AssignmentSubmissionService(MyDbContext context)
        {
            _context = context;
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

            _context.AssignmentSubmissions.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
