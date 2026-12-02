using MovieApplication.Data;
using MovieApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace MovieApplication.Repositories
{
    public class MovieRepository : GenericRepository<Movie>, IMovieRepository

    {
        private readonly ApplicationDbContext _context;

        public MovieRepository(ApplicationDbContext context)
            : base(context)
        {

            _context = context;
        }

        public List<Movie> GetMoviesWithGenre()
        {
            throw new NotImplementedException();
        }

        public List<Movie> GetMoviesWithGenres()
        {

            return _context.Movies
            .Include(m => m.Genre)
            .ToList();
        }
    }
}