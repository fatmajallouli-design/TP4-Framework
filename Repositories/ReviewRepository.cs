using ASPCoreFirstApp.Models;
using MongoDB.Driver;

namespace ASPCoreFirstApp.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewRepository(IMongoCollection<Review> reviews)
        {
            _reviews = reviews;
        }

        public Task<List<Review>> GetByMovieAsync(int movieId) =>
            _reviews.Find(r => r.MovieId == movieId)
                    .SortByDescending(r => r.CreatedAt)
                    .ToListAsync();

        public Task<List<Review>> GetAllAsync() =>
            _reviews.Find(_ => true)
                    .SortByDescending(r => r.CreatedAt)
                    .ToListAsync();

        public Task AddAsync(Review review) =>
            _reviews.InsertOneAsync(review);

        public async Task<double?> GetAverageAsync(int movieId)
        {
            var result = await _reviews.Aggregate()
                .Match(r => r.MovieId == movieId && r.Rating != null)
                .Group(r => r.MovieId, g => new { Average = g.Average(x => x.Rating) })
                .FirstOrDefaultAsync();

            return result?.Average;
        }
    }
}