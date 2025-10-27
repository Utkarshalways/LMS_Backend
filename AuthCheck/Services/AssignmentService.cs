using AuthCheck.Data;
using AuthCheck.Entities;
using AuthCheck.Model;
using AuthCheck.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly MyDbContext _context;

        public AssignmentService(MyDbContext context)
        {
            _context = context;
        }

        public async Task<AssignmentReadDto> CreateAsync(AssignmentCreateDto dto)
        {
            var entity = new Assignment
            {
                Title = dto.Title,
                Description = dto.Description,
                CourseId = dto.CourseId
            };
            _context.Assignments.Add(entity);
            await _context.SaveChangesAsync();
            return new AssignmentReadDto
            {
                AssignmentId = entity.AssignmentId,
                Title = entity.Title,
                Description = entity.Description,
                CourseId = entity.CourseId
            };
        }

        public async Task<AssignmentReadDto?> GetByIdAsync(long id)
        {
            var entity = await _context.Assignments.FindAsync(id);
            if (entity == null) return null;
            return new AssignmentReadDto
            {
                AssignmentId = entity.AssignmentId,
                Title = entity.Title,
                Description = entity.Description,
                CourseId = entity.CourseId
            };
        }

        public async Task<IEnumerable<AssignmentReadDto>> GetByCourseAsync(long courseId)
        {
            var assignments = await _context.Assignments
                .Where(x => x.CourseId == courseId)
                .ToListAsync();

            return assignments.Select(a => new AssignmentReadDto
            {
                AssignmentId = a.AssignmentId,
                Title = a.Title,
                Description = a.Description,
                CourseId = a.CourseId
            });
        }

        public async Task<AssignmentReadDto?> UpdateAsync(AssignmentUpdateDto dto)
        {
            var entity = await _context.Assignments.FindAsync(dto.AssignmentId);
            if (entity == null) return null;

            entity.Title = dto.Title;
            entity.Description = dto.Description;
            await _context.SaveChangesAsync();

            return new AssignmentReadDto
            {
                AssignmentId = entity.AssignmentId,
                Title = entity.Title,
                Description = entity.Description,
                CourseId = entity.CourseId
            };
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var entity = await _context.Assignments.FindAsync(id);
            if (entity == null) return false;

            _context.Assignments.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
