using MIDTERM1WT.Models;
using System.Collections.Generic;

namespace MIDTERM1WT.Repositories
{
    public interface IRepository
    {
        IEnumerable<Movie> GetAll();
        Movie? GetById(int id);
        void Add(Movie movie);
        void Update(Movie movie);
        void Delete(Movie movie);
        void Save();
    }
}