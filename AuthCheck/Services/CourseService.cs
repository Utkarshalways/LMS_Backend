using AuthCheck.Data;
using AuthCheck.Model; 
using AuthCheck.Entities;
using AuthCheck.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuthCheck.Services
{
    public class CourseService : ICourseService
    {
        private readonly MyDbContext _context;

        public CourseService(MyDbContext context)
        {
            _context = context;
        }

        public async Task<CourseReadDto> CreateCourseAsync(CourseCreateDto dto, string userId)
        {
            var course = new Course
            {
                Title = dto.Title,
                Description = dto.Description,
                IsPublished = dto.IsPublished,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return new CourseReadDto
            {
                CourseId = course.CourseId,
                Title = course.Title,
                Description = course.Description,
                IsPublished = course.IsPublished,
                CreatedBy = course.CreatedBy,
                CreatedAt = course.CreatedAt
            };
        }


        public async Task<List<CourseReadDto>> GetAllCoursesAsync()
        {
            var courses = await _context.Courses
                .Include(c => c.Modules)
                .Include(c => c.Assignments)
                .Include(c => c.Tests)
                .Include(c => c.Enrollments)
                .ToListAsync();

            // Manual mapping for simplicity (use AutoMapper for less boilerplate)
            return courses.Select(c => new CourseReadDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                IsPublished = c.IsPublished,
                Modules = c.Modules?.Select(m => new ModuleReadDto
                {
                    ModuleId = m.ModuleId,
                    Title = m.Title,
                    Description = m.Description,
                    CourseId = c.CourseId,
                    ContentItems = m.ContentItems?.Select(ci => new ContentItemReadDto
                    {
                        ContentItemId = ci.ContentItemId,
                        Title = ci.Title,
                        Content = ci.Content,
                        ModuleId = m.ModuleId
                    }).ToList() ?? new List<ContentItemReadDto>()
                }).ToList() ?? new List<ModuleReadDto>(),
                Assignments = c.Assignments?.Select(a => new AssignmentReadDto
                {
                    AssignmentId = a.AssignmentId,
                    Title = a.Title,
                    Description = a.Description,
                    CourseId = c.CourseId
                }).ToList() ?? new List<AssignmentReadDto>(),
                Tests = c.Tests?.Select(t => new TestReadDto
                {
                    TestId = t.TestId,
                    Title = t.Title,
                    CourseId = c.CourseId
                }).ToList() ?? new List<TestReadDto>(),
                Enrollments = c.Enrollments?.Select(e => new EnrollmentReadDto
                {
                    EnrollmentId = e.EnrollmentId,
                    CourseId = c.CourseId,
                    UserId = e.UserId,
                    Status = e.Status
                }).ToList() ?? new List<EnrollmentReadDto>()
            }).ToList();
        }

        public async Task<CourseReadDto?> GetCourseByIdAsync(long courseId)
        {
            var c = await _context.Courses
                .Include(c => c.Modules)
                .Include(c => c.Assignments)
                .Include(c => c.Tests)
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.CourseId == courseId);

            if (c == null) return null;

            return new CourseReadDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                IsPublished = c.IsPublished,
                Modules = c.Modules?.Select(m => new ModuleReadDto
                {
                    ModuleId = m.ModuleId,
                    Title = m.Title,
                    Description = m.Description,
                    CourseId = c.CourseId,
                    ContentItems = m.ContentItems?.Select(ci => new ContentItemReadDto
                    {
                        ContentItemId = ci.ContentItemId,
                        Title = ci.Title,
                        Content = ci.Content,
                        ModuleId = m.ModuleId
                    }).ToList() ?? new List<ContentItemReadDto>()
                }).ToList() ?? new List<ModuleReadDto>(),
                Assignments = c.Assignments?.Select(a => new AssignmentReadDto
                {
                    AssignmentId = a.AssignmentId,
                    Title = a.Title,
                    Description = a.Description,
                    CourseId = c.CourseId
                }).ToList() ?? new List<AssignmentReadDto>(),
                Tests = c.Tests?.Select(t => new TestReadDto
                {
                    TestId = t.TestId,
                    Title = t.Title,
                    CourseId = c.CourseId
                }).ToList() ?? new List<TestReadDto>(),
                Enrollments = c.Enrollments?.Select(e => new EnrollmentReadDto
                {
                    EnrollmentId = e.EnrollmentId,
                    CourseId = c.CourseId,
                    UserId = e.UserId,
                    Status = e.Status
                }).ToList() ?? new List<EnrollmentReadDto>()
            };
        }

        public async Task<CourseReadDto?> UpdateCourseAsync(CourseUpdateDto dto)
        {
            var course = await _context.Courses.FindAsync(dto.CourseId);
            if (course == null)
                return null;

            course.Title = dto.Title;
            course.Description = dto.Description;
            course.IsPublished = dto.IsPublished;
            await _context.SaveChangesAsync();

            // Optionally, you can refetch and map with related entities like GetCourseByIdAsync(course.CourseId)
            return new CourseReadDto
            {
                CourseId = course.CourseId,
                Title = course.Title,
                Description = course.Description,
                IsPublished = course.IsPublished,
                Modules = new List<ModuleReadDto>(),
                Assignments = new List<AssignmentReadDto>(),
                Tests = new List<TestReadDto>(),
                Enrollments = new List<EnrollmentReadDto>()
            };
        }

        public async Task<bool> DeleteCourseAsync(long courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
                return false;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
