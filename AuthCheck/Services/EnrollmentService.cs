using AuthCheck.Data;
using AuthCheck.Entities;
using AuthCheck.Model;
using AuthCheck.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly MyDbContext _context;

        public EnrollmentService(MyDbContext context)
        {
            _context = context;
        }

        public async Task<EnrollmentReadDto> CreateAsync(EnrollmentCreateDto dto)
        {
            var entity = new Enrollment
            {
                CourseId = dto.CourseId,
                UserId = dto.UserId,
                Status = dto.Status
            };
            _context.Enrollments.Add(entity);
            await _context.SaveChangesAsync();

            return new EnrollmentReadDto
            {
                EnrollmentId = entity.EnrollmentId,
                CourseId = entity.CourseId,
                UserId = entity.UserId,
                Status = entity.Status
            };
        }

        public async Task<EnrollmentReadDto?> GetByIdAsync(long id)
        {
            var e = await _context.Enrollments.FindAsync(id);
            if (e == null) return null;
            return new EnrollmentReadDto
            {
                EnrollmentId = e.EnrollmentId,
                CourseId = e.CourseId,
                UserId = e.UserId,
                Status = e.Status
            };
        }

        public async Task<IEnumerable<EnrollmentReadDto>> GetByCourseAsync(long courseId)
        {
            var items = await _context.Enrollments
                .Where(x => x.CourseId == courseId)
                .ToListAsync();

            return items.Select(e => new EnrollmentReadDto
            {
                EnrollmentId = e.EnrollmentId,
                CourseId = e.CourseId,
                UserId = e.UserId,
                Status = e.Status
            });
        }

        public async Task<IEnumerable<EnrollmentReadDto>> GetByUserAsync(Guid userId)
        {
            var items = await _context.Enrollments
                .Where(x => x.UserId == userId)
                .ToListAsync();

            return items.Select(e => new EnrollmentReadDto
            {
                EnrollmentId = e.EnrollmentId,
                CourseId = e.CourseId,
                UserId = e.UserId,
                Status = e.Status
            });
        }

        public async Task<EnrollmentReadDto?> UpdateAsync(EnrollmentUpdateDto dto)
        {
            var e = await _context.Enrollments.FindAsync(dto.EnrollmentId);
            if (e == null) return null;

            e.Status = dto.Status;
            await _context.SaveChangesAsync();

            return new EnrollmentReadDto
            {
                EnrollmentId = e.EnrollmentId,
                CourseId = e.CourseId,
                UserId = e.UserId,
                Status = e.Status
            };
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var e = await _context.Enrollments.FindAsync(id);
            if (e == null) return false;

            _context.Enrollments.Remove(e);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<List<EnrollmentReadDto>> GetAllPendingRequestsAsync()
        {
            var myCourseIds = await _context.Courses
                .Select(c=> c.CourseId)
                .ToListAsync();

            var pendingEnrollments = await _context.Enrollments
                .Where(e => myCourseIds.Contains(e.CourseId) && e.Status.ToLower() == "pending")
                .ToListAsync();

            return pendingEnrollments.Select(e => new EnrollmentReadDto
            {
                EnrollmentId = e.EnrollmentId,
                CourseId = e.CourseId,
                UserId = e.UserId,
                Status = e.Status
            }).ToList();
        }

        public async Task<List<EnrollmentReadDto>> GetPendingRequestsForInstructorAsync(string instructorUserName)
        {
            // Get all courses by this instructor
            var myCourseIds = await _context.Courses
                .Where(c => c.CreatedBy == instructorUserName)
                .Select(c => c.CourseId)
                .ToListAsync();

            // Get all pending enrollments for those courses
            var pendingEnrollments = await _context.Enrollments
                .Where(e => myCourseIds.Contains(e.CourseId) && e.Status.ToLower() == "pending")
                .ToListAsync();

            // Map to DTOs (replace with your actual DTO mapping)
            return pendingEnrollments.Select(e => new EnrollmentReadDto
            {
                EnrollmentId = e.EnrollmentId,
                CourseId = e.CourseId,
                UserId = e.UserId,
                Status = e.Status
                
            }).ToList();
        }
    }
}
