using AuthCheck.Data;
using AuthCheck.Entities; // update namespaces as necessary
using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.EntityFrameworkCore;

public class ContentItemService : IContentItemService
{
    private readonly MyDbContext _context;

    public ContentItemService(MyDbContext context)
    {
        _context = context;
    }

    public async Task<ContentItemReadDto> CreateAsync(ContentItemCreateDto dto)
    {
        var entity = new ContentItem
        {
            Title = dto.Title,
            Content = dto.Content,
            ModuleId = dto.ModuleId
        };
        _context.ContentItems.Add(entity);
        await _context.SaveChangesAsync();
        return new ContentItemReadDto
        {
            ContentItemId = entity.ContentItemId,
            Title = entity.Title,
            Content = entity.Content,
            ModuleId = entity.ModuleId
        };
    }

    public async Task<ContentItemReadDto?> GetByIdAsync(long contentItemId)
    {
        var entity = await _context.ContentItems.FindAsync(contentItemId);
        return entity == null
            ? null
            : new ContentItemReadDto
            {
                ContentItemId = entity.ContentItemId,
                Title = entity.Title,
                Content = entity.Content,
                ModuleId = entity.ModuleId
            };
    }

    public async Task<IEnumerable<ContentItemReadDto>> GetByModuleAsync(long moduleId)
    {
        var items = await _context.ContentItems
            .Where(ci => ci.ModuleId == moduleId)
            .ToListAsync();

        return items.Select(entity => new ContentItemReadDto
        {
            ContentItemId = entity.ContentItemId,
            Title = entity.Title,
            Content = entity.Content,
            ModuleId = entity.ModuleId
        });
    }

    public async Task<ContentItemReadDto?> UpdateAsync(ContentItemUpdateDto dto)
    {
        var entity = await _context.ContentItems.FindAsync(dto.ContentItemId);
        if (entity == null) return null;
        entity.Title = dto.Title;
        entity.Content = dto.Content;
        await _context.SaveChangesAsync();
        return new ContentItemReadDto
        {
            ContentItemId = entity.ContentItemId,
            Title = entity.Title,
            Content = entity.Content,
            ModuleId = entity.ModuleId
        };
    }

    public async Task<bool> DeleteAsync(long contentItemId)
    {
        var entity = await _context.ContentItems.FindAsync(contentItemId);
        if (entity == null) return false;
        _context.ContentItems.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
