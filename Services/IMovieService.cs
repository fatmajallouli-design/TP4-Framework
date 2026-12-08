using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;

namespace ASPCoreFirstApp.Services
{
    public interface IMovieService
    {
        // ---------- I.4 : requêtes LINQ demandées ----------
        Task<List<Movie>> GetByGenreNameAsync(string genreName);                // 1
        Task<List<Movie>> GetAllSortedAsync();                                  // 2
        Task<List<Movie>> GetByGenreIdAsync(Guid genreId);                      // 3
        Task<List<Movie>> GetAvailableByGenreAsync(Guid genreId, string? sortOrder, int page, int pageSize); // 4

        // ---------- I.5 : requêtes LINQ avancées ----------
        Task<List<MovieListItemVm>> GetMovieListAsync();                        // 5
        Task<List<MovieCountByGenreVm>> GetMovieCountByGenreAsync();            // 6
        Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable); // 7
        Task<bool> CanDeleteGenreAsync(Guid genreId);                           // 8

        // ---------- Utilisées par MovieController (le contrôleur ne touche plus au DbContext) ----------
        Task<(List<Movie> Movies, int Page, int TotalPages)> GetPageAsync(string? sortOrder, int page, int pageSize);
        Task<Movie?> GetByIdAsync(int id);
        Task<Movie?> GetWithGenreAsync(int id);
        Task<List<Genre>> GetGenresAsync();
        Task CreateAsync(Movie movie);
        Task<bool> UpdateAsync(Movie movie);
        Task DeleteAsync(int id);
    }
}
