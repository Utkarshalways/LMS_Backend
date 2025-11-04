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

        public async Task<CourseReadDto> CreateCourseAsync(CourseCreateDto dto, string username)
        {
            var course = new Course
            {
                Title = dto.Title,
                Description = dto.Description,
                IsPublished = dto.IsPublished,
                CreatedBy = username,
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
                    .ThenInclude(m => m.Assignments)
                .Include(c => c.Modules)
                    .ThenInclude(m => m.ContentItems)
                .Include(c => c.Tests)
                .Include(c => c.Enrollments)
                .ToListAsync();

            return courses.Select(c => new CourseReadDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                IsPublished = c.IsPublished,
                CreatedBy = c.CreatedBy,
                CreatedAt = c.CreatedAt,
                Modules = c.Modules?.Select(m => new ModuleReadDto
                {
                    ModuleId = m.ModuleId,
                    Title = m.Title,
                    Description = m.Description,
                    CourseId = c.CourseId,
                    Assignments = m.Assignments?.Select(a => new AssignmentReadDto
                    {
                        AssignmentId = a.AssignmentId,
                        Title = a.Title,
                        Description = a.Description,
                        ModuleId = m.ModuleId
                    }).ToList() ?? new List<AssignmentReadDto>(),
                    ContentItems = m.ContentItems?.Select(ci => new ContentItemReadDto
                    {
                        ContentItemId = ci.ContentItemId,
                        Title = ci.Title,
                        Content = ci.Content,
                        ModuleId = m.ModuleId
                    }).ToList() ?? new List<ContentItemReadDto>()
                }).ToList() ?? new List<ModuleReadDto>(),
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
                    .ThenInclude(m => m.Assignments)
                .Include(c => c.Modules)
                    .ThenInclude(m => m.ContentItems)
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
                CreatedBy = c.CreatedBy,
                CreatedAt = c.CreatedAt,
                Modules = c.Modules?.Select(m => new ModuleReadDto
                {
                    ModuleId = m.ModuleId,
                    Title = m.Title,
                    Description = m.Description,
                    CourseId = c.CourseId,
                    Assignments = m.Assignments?.Select(a => new AssignmentReadDto
                    {
                        AssignmentId = a.AssignmentId,
                        Title = a.Title,
                        Description = a.Description,
                        ModuleId = m.ModuleId
                    }).ToList() ?? new List<AssignmentReadDto>(),
                    ContentItems = m.ContentItems?.Select(ci => new ContentItemReadDto
                    {
                        ContentItemId = ci.ContentItemId,
                        Title = ci.Title,
                        Content = ci.Content,
                        ModuleId = m.ModuleId
                    }).ToList() ?? new List<ContentItemReadDto>()
                }).ToList() ?? new List<ModuleReadDto>(),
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

            return new CourseReadDto
            {
                CourseId = course.CourseId,
                Title = course.Title,
                Description = course.Description,
                IsPublished = course.IsPublished,
                CreatedBy = course.CreatedBy,
                CreatedAt = course.CreatedAt,
                Modules = new List<ModuleReadDto>(),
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


        public async Task<double> GetUserCourseProgressPercent(long courseId, Guid userId)
        {
            // 1. Get all modules for the course
            var modules = await _context.Modules
                .Where(m => m.CourseId == courseId)
                .Include(m => m.Assignments)
                .ToListAsync();

            if (modules.Count == 0) return 0;

            // 2. Get all assignment 
            var assignmentPerModule = modules
                .ToDictionary(
                    m => m.ModuleId,
                    m => m.Assignments?.Select(a => a.AssignmentId).ToList() ?? new List<long>()
                );

            // 3. Get all user submissions for any assignment in these modules
            var allAssignmentIds = assignmentPerModule.SelectMany(x => x.Value).Distinct().ToList();

            var userAssignmentSubmissions = await _context.AssignmentSubmissions
                .Where(s => allAssignmentIds.Contains(s.AssignmentId) && s.UserId == userId)
                .Select(s => s.AssignmentId)
                .ToListAsync();

            // 4. For each module, consider it completed if user submitted for any assignment in it
            int completedModuleCount = assignmentPerModule.Count(kvp =>
                kvp.Value.Any(assignId => userAssignmentSubmissions.Contains(assignId))
            );

            double percent = (double)completedModuleCount / modules.Count * 100.0;
            return Math.Round(percent, 2);
        }


        public async Task<List<CourseReadDto>> GetCoursesFiltered(string? search = null)
        {
            var query = _context.Courses
                .Include(c => c.Modules)
                    .ThenInclude(m => m.Assignments)
                .Include(c => c.Modules)
                    .ThenInclude(m => m.ContentItems)
                .Include(c => c.Tests)
                .Include(c => c.Enrollments)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                
                query = query.Where(c => c.Title.Contains(search) ||
                                         c.Description.Contains(search));
            }

            var courses = await query.ToListAsync();

            return courses.Select(c => new CourseReadDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                IsPublished = c.IsPublished,
                CreatedBy = c.CreatedBy,
                CreatedAt = c.CreatedAt,
                Modules = c.Modules?.Select(m => new ModuleReadDto
                {
                    ModuleId = m.ModuleId,
                    Title = m.Title,
                    Description = m.Description,
                    CourseId = c.CourseId,
                    Assignments = m.Assignments?.Select(a => new AssignmentReadDto
                    {
                        AssignmentId = a.AssignmentId,
                        Title = a.Title,
                        Description = a.Description,
                        ModuleId = m.ModuleId
                    }).ToList() ?? new List<AssignmentReadDto>(),
                    ContentItems = m.ContentItems?.Select(ci => new ContentItemReadDto
                    {
                        ContentItemId = ci.ContentItemId,
                        Title = ci.Title,
                        Content = ci.Content,
                        ModuleId = m.ModuleId
                    }).ToList() ?? new List<ContentItemReadDto>()
                }).ToList() ?? new List<ModuleReadDto>(),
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


    }
}
