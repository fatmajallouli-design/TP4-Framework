using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Services
{
    public interface IGenreService
    {
        Task<List<Genre>> GetAllAsync();
        Task CreateAsync(Genre genre);
        Task<(bool Success, string? Error)> DeleteAsync(Guid id);
    }
}
