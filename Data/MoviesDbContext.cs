using Microsoft.EntityFrameworkCore;
using MIDTERM1WT.Models;

namespace MIDTERM1WT.Data
{
    public class MoviesDbContext : DbContext
    {
        public MoviesDbContext(DbContextOptions<MoviesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
    }
}