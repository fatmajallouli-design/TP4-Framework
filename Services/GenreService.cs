using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Services
{
    // Service des genres : GenreController → GenreService → IGenericRepository<Genre> → ApplicationDbContext
    public class GenreService : IGenreService
    {
        private readonly IGenericRepository<Genre> _genres;
        private readonly IMovieService _movies;

        public GenreService(IGenericRepository<Genre> genres, IMovieService movies)
        {
            _genres = genres;
            _movies = movies;
        }

        public Task<List<Genre>> GetAllAsync() =>
            _genres.Query()
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .ToListAsync();

        public async Task CreateAsync(Genre genre)
        {
            await _genres.AddAsync(genre);
            await _genres.SaveChangesAsync();
        }

        // Suppression autorisée seulement si le genre ne contient aucun film (requête 8)
        public async Task<(bool Success, string? Error)> DeleteAsync(Guid id)
        {
            if (!await _movies.CanDeleteGenreAsync(id))
                return (false, "Impossible de supprimer ce genre : il contient encore des films.");

            var genre = await _genres.GetByIdAsync(id);
            if (genre == null)
                return (false, "Genre introuvable.");

            _genres.Remove(genre);
            await _genres.SaveChangesAsync();
            return (true, null);
        }
    }
}
