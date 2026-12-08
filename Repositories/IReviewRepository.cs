using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Repositories
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetByMovieAsync(int movieId);
        Task AddAsync(Review review);
        Task<double?> GetAverageAsync(int movieId);
        Task<List<Review>> GetAllAsync();
    }
}