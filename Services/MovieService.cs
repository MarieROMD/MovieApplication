using MovieApplication.Data;
using MovieApplication.DTO;
using Microsoft.EntityFrameworkCore;

using MovieApplication.Models;
using MovieApplication.Repositories;

namespace MovieApplication.Services
{
    public class MovieService : IMovieService
    {
        /* private readonly IGenericRepository<Movie> _repository;

         public MovieService(IGenericRepository<Movie> repository)
         {
             _repository = repository;
         }

         public void Add(Movie movie)
         {
             _repository.Add(movie);
         }

         public List<Movie> GetAllMovies()
         {
             return _repository.GetAll();
         }*/

        private readonly IMovieRepository _repository;


        public MovieService(IMovieRepository movieRepository)
        {

            _repository = movieRepository;

        }

        public void Add(Movie movie)
        {
            throw new NotImplementedException();
        }

        public List<Movie> GetMoviesWithGenres()
        {

            return _repository.GetMoviesWithGenres();


        }

    }
}





      /*  private readonly ApplicationDbContext _context;

        public MovieService(ApplicationDbContext context)
        {
            _context = context;
        }



        public void Add(Movie movie)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
        }

      

        }

     

        /* // Récupérer les films Action disponibles
         public List<Movie> GetAvailableActionMovies()
         {
             return _context.Movies
                 .Where(m => m.Genre != null
                     && m.Genre.Name == "Action"
                     && m.Stock > 0)
                 .ToList();
         }

         // Trier les films par date puis par nom
         public List<Movie> GetMoviesOrdered()
         {
             return _context.Movies
                 .OrderBy(m => m.DateAdded)
                 .ThenBy(m => m.Name)
                 .ToList();
         }

         // Compter le nombre total de films
         public int GetTotalMovies()
         {
             return _context.Movies.Count();
         }

         // Récupérer les films avec leurs genres
         public List<MovieGenreDTO> GetMoviesWithGenres()
         {
             var result =
                 from m in _context.Movies
                 join g in _context.Genres
                     on m.GenreId equals g.Id
                 select new MovieGenreDTO
                 {
                     MovieTitle = m.Name,
                     GenreTitle = g.Name
                 };

             return result.ToList();
         }*/
    

