using MIDTERM1WT.Data;
using MIDTERM1WT.Models;
using System.Collections.Generic;
using System.Linq;

namespace MIDTERM1WT.Repositories
{
    public class MovieRepository : IRepository
    {
        private readonly MoviesDbContext _context;

        public MovieRepository(MoviesDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Movie> GetAll()
        {
            return _context.Movies.ToList();
        }

        public Movie? GetById(int id)
        {
            return _context.Movies.Find(id);
        }

        public void Add(Movie movie)
        {
            _context.Movies.Add(movie);
        }

        public void Update(Movie movie)
        {
            _context.Movies.Update(movie);
        }

        public void Delete(Movie movie)
        {
            _context.Movies.Remove(movie);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}