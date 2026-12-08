using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.ViewModels;

namespace ASPCoreFirstApp.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movies;
        private readonly IGenericRepository<Genre> _genres;

        public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres)
        {
            _movies = movies;
            _genres = genres;
        }

        public async Task<List<Movie>> GetByGenreNameAsync(string genreName) =>
            await _movies.Query()
                .Include(m => m.Genre)
                .Where(m => m.Genre!.Name == genreName)
                .ToListAsync();

        public async Task<List<Movie>> GetAllSortedAsync() =>
            await _movies.Query()
                .Include(m => m.Genre)
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Genre!.Name)
                .ToListAsync();

        public Task<List<Movie>> GetByGenreIdAsync(Guid genreId) =>
            _movies.GetByGenreAsync(genreId);

        public async Task<List<Movie>> GetAvailableByGenreAsync(Guid genreId, string? sortOrder, int page, int pageSize) =>
            await BuildAvailableByGenreQuery(genreId, sortOrder, page, pageSize)
                .ToListAsync();


        //requete 4
        private IQueryable<Movie> BuildAvailableByGenreQuery(Guid genreId, string? sortOrder, int page, int pageSize)
        {
            if (page < 1) page = 1;

            IQueryable<Movie> query = _movies.Query()
                .Include(m => m.Genre)
                .Where(m => m.IsAvailable && m.GenreId == genreId);

            query = sortOrder == "name_desc"
                ? query.OrderByDescending(m => m.Name)
                : query.OrderBy(m => m.Name);

            return query
                .Skip((page - 1) * pageSize)   
                .Take(pageSize);               
        }

        public void AfficherSqlRequete4(Guid genreId)
        {
            var requetePaginee = BuildAvailableByGenreQuery(
                genreId, sortOrder: null, page: 2, pageSize: 5);

            Console.WriteLine("=== Requête avec pagination SQL ===");
            Console.WriteLine(requetePaginee.ToQueryString());

            var requeteAvantToList = _movies.Query()
                .Include(m => m.Genre);

            Console.WriteLine("=== Requête avant ToList() trop tôt ===");
            Console.WriteLine(requeteAvantToList.ToQueryString());

            var filmsCharges = requeteAvantToList.ToList();

            var pageEnMemoire = filmsCharges
                .Where(m => m.IsAvailable && m.GenreId == genreId)
                .OrderBy(m => m.Name)
                .Skip(5)
                .Take(5)
                .ToList();

            Console.WriteLine($"Films sur la page : {pageEnMemoire.Count}");
        }


        //requete 5
        public Task<List<MovieListItemVm>> GetMovieListAsync()
        {
            return _movies.Query()
                .Select(movie => new MovieListItemVm
                {
                    Name = movie.Name,
                    GenreName = movie.Genre!.Name,
                    IsAvailable = movie.IsAvailable
                })
                .ToListAsync();
        }


        //requete 6
        public Task<List<MovieCountByGenreVm>> GetMovieCountByGenreAsync()
        {
            var counts = _movies.Query()
                .GroupBy(m => m.GenreId)
                .Select(g => new { GenreId = g.Key, Count = g.Count() });

            return _genres.Query()
                .GroupJoin(counts, genre => genre.Id, count => count.GenreId,
                    (genre, matches) => new { genre.Name, Matches = matches })
                .SelectMany(g => g.Matches.DefaultIfEmpty(),
                    (g, count) => new { g.Name, Count = count == null ? 0 : count.Count })
                .OrderByDescending(g => g.Count)
                .Select(g => new MovieCountByGenreVm
                {
                    GenreName = g.Name,
                    Count = g.Count
                })
                .ToListAsync();
        }


        //requete 7
        public Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
        {
            IQueryable<Movie> query = _movies.Query()
                .Include(m => m.Genre);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string term = keyword.Trim().ToLower();
                query = query.Where(m => m.Name.ToLower().Contains(term));
            }

            if (genreId.HasValue)
            {
                query = query.Where(m => m.GenreId == genreId.Value);
            }

            if (onlyAvailable)
            {
                query = query.Where(m => m.IsAvailable);
            }

            return query.ToListAsync();
        }


        //requete 8 : Any + All
        public async Task<bool> CanDeleteGenreAsync(Guid genreId)
        {
            // Any : le genre existe-t-il ?
            bool genreExists = await _genres.Query()
                .AnyAsync(g => g.Id == genreId);

            if (!genreExists)
                return false;

            // All : "tous les films ont un AUTRE genre" = aucun film dans ce genre
            // (équivalent à : !Any(m => m.GenreId == genreId))
            return await _movies.Query()
                .AllAsync(m => m.GenreId != genreId);
        }


        // =====================================================================
        // Méthodes utilisées par MovieController.
        // Règle du TP4 : Controller → Service → Repository → DbContext.
        // Le contrôleur ne référence plus ApplicationDbContext : tout passe ici.
        // =====================================================================

        // Index : tri dynamique + pagination (code déplacé depuis le contrôleur)
        public async Task<(List<Movie> Movies, int Page, int TotalPages)> GetPageAsync(
            string? sortOrder, int page, int pageSize)
        {
            IQueryable<Movie> query = _movies.Query()
                .Include(m => m.Genre)
                .AsNoTracking();

            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(m => m.Name),
                "genre" => query.OrderBy(m => m.Genre!.Name),
                "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
                _ => query.OrderBy(m => m.Name)
            };

            int total = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(total / (double)pageSize);

            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var movies = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (movies, page, totalPages);
        }

        // Un film (suivi par EF, pour le modifier)
        public Task<Movie?> GetByIdAsync(int id) =>
            _movies.GetByIdAsync(id);

        // Un film avec son genre (lecture seule : Details, Delete)
        public Task<Movie?> GetWithGenreAsync(int id) =>
            _movies.Query()
                .Include(m => m.Genre)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

        // Liste déroulante des genres
        public Task<List<Genre>> GetGenresAsync() =>
            _genres.Query()
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .ToListAsync();

        // Création : IsAvailable est toujours true (jamais saisi par l'utilisateur)
        public async Task CreateAsync(Movie movie)
        {
            movie.IsAvailable = true;
            await _movies.AddAsync(movie);
            await _movies.SaveChangesAsync();
        }

        // Modification : on recharge le film et on ne change QUE le nom et le genre.
        // Sinon IsAvailable (absent du formulaire) serait remis à true,
        // et [ConcurrencyCheck] lèverait une exception pour un film loué.
        public async Task<bool> UpdateAsync(Movie movie)
        {
            var existing = await _movies.GetByIdAsync(movie.Id);
            if (existing == null)
                return false;

            existing.Name = movie.Name;
            existing.GenreId = movie.GenreId;

            await _movies.SaveChangesAsync();
            return true;
        }

        // Suppression
        public async Task DeleteAsync(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie == null)
                return;

            _movies.Remove(movie);
            await _movies.SaveChangesAsync();
        }
    }
}
