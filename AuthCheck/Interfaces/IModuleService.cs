using AuthCheck.Entities;
using AuthCheck.Model;

namespace AuthCheck.Interfaces
{
    public interface IModuleService
    {
        Task<ModuleReadDto> CreateModuleAsync(ModuleCreateDto createDto);
        Task<IEnumerable<ModuleReadDto>> GetModulesByCourseIdAsync(long courseId);
        Task<ModuleReadDto?> GetModuleByIdAsync(long moduleId);
        Task<ModuleReadDto?> UpdateModuleAsync(ModuleUpdateDto updateDto);
        Task<bool> DeleteModuleAsync(long moduleId);
    }

}
