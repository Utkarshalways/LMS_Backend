using AuthCheck.Entities;
using AuthCheck.Interfaces;
using AuthCheck.Data;
using AuthCheck.Model;
using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Services
{
    public class ModuleService : IModuleService
    {
        private readonly MyDbContext _context;

        public ModuleService(MyDbContext context)
        {
            _context = context;
        }

        public async Task<ModuleReadDto> CreateModuleAsync(ModuleCreateDto dto)
        {
            var module = new Module
            {
                Title = dto.Title,
                Description = dto.Description,
                CourseId = dto.CourseId
                // Map ContentItems if needed
            };
            _context.Modules.Add(module);
            await _context.SaveChangesAsync();

            return new ModuleReadDto
            {
                ModuleId = module.ModuleId,
                Title = module.Title,
                Description = module.Description,
                CourseId = module.CourseId,
                ContentItems = new List<ContentItemReadDto>()  // Map items here if needed
            };
        }

        public async Task<IEnumerable<ModuleReadDto>> GetModulesByCourseIdAsync(long courseId)
        {
            var modules = await _context.Modules
                .Include(m => m.ContentItems) // if relationship exists
                .Where(m => m.CourseId == courseId)
                .ToListAsync();

            return modules.Select(module => new ModuleReadDto
            {
                ModuleId = module.ModuleId,
                Title = module.Title,
                Description = module.Description,
                CourseId = module.CourseId,
                ContentItems = module.ContentItems?.Select(ci => new ContentItemReadDto
                {
                    ContentItemId = ci.ContentItemId,
                    Title = ci.Title,
                    Content = ci.Content,
                    ModuleId = ci.ModuleId
                }).ToList() ?? new List<ContentItemReadDto>()
            });
        }

        public async Task<ModuleReadDto?> GetModuleByIdAsync(long moduleId)
        {
            var module = await _context.Modules
                .Include(m => m.ContentItems)
                .FirstOrDefaultAsync(m => m.ModuleId == moduleId);

            if (module == null)
                return null;

            return new ModuleReadDto
            {
                ModuleId = module.ModuleId,
                Title = module.Title,
                Description = module.Description,
                CourseId = module.CourseId,
                ContentItems = module.ContentItems?.Select(ci => new ContentItemReadDto
                {
                    ContentItemId = ci.ContentItemId,
                    Title = ci.Title,
                    Content = ci.Content,
                    ModuleId = ci.ModuleId
                }).ToList() ?? new List<ContentItemReadDto>()
            };
        }

        public async Task<ModuleReadDto?> UpdateModuleAsync(ModuleUpdateDto dto)
        {
            var existing = await _context.Modules
                .Include(m => m.ContentItems)
                .FirstOrDefaultAsync(m => m.ModuleId == dto.ModuleId);

            if (existing == null)
                return null;

            // Update fields
            existing.Title = dto.Title;
            existing.Description = dto.Description;
            // Optionally, update other fields or relationships

            await _context.SaveChangesAsync();

            return new ModuleReadDto
            {
                ModuleId = existing.ModuleId,
                Title = existing.Title,
                Description = existing.Description,
                CourseId = existing.CourseId,
                ContentItems = existing.ContentItems?.Select(ci => new ContentItemReadDto
                {
                    ContentItemId = ci.ContentItemId,
                    Title = ci.Title,
                    Content = ci.Content,
                    ModuleId = ci.ModuleId
                }).ToList() ?? new List<ContentItemReadDto>()
            };
        }

        public async Task<bool> DeleteModuleAsync(long moduleId)
        {
            var module = await _context.Modules.FindAsync(moduleId);
            if (module == null)
                return false;

            _context.Modules.Remove(module);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
