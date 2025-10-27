using AuthCheck.Model;

namespace AuthCheck.Interfaces
{
    public interface IContentItemService
    {
        Task<ContentItemReadDto> CreateAsync(ContentItemCreateDto dto);
        Task<ContentItemReadDto?> GetByIdAsync(long contentItemId);
        Task<IEnumerable<ContentItemReadDto>> GetByModuleAsync(long moduleId);
        Task<ContentItemReadDto?> UpdateAsync(ContentItemUpdateDto dto);
        Task<bool> DeleteAsync(long contentItemId);
    }
}
