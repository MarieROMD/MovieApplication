using MovieApplication.Models;

namespace MovieApplication.Repositories
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        List<Movie> GetMoviesWithGenres();
    }
}
