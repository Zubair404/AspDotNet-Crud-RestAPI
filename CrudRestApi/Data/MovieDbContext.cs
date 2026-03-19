using Microsoft.EntityFrameworkCore;

namespace CrudRestApi.Data
{
    public class MovieDbContext(DbContextOptions<MovieDbContext> options) : DbContext(options)
    {
        public DbSet<Models.Movie> Movies => Set<Models.Movie>();
        public DbSet<Models.MovieDetail> MovieDetails => Set<Models.MovieDetail>();
    }
}

/*
 * Traditional Code Style
 public class MovieDbContext : DbContext
{
    public MovieDbContext(DbContextOptions<MovieDbContext> options)
        : base(options)
    {
    }

    public DbSet<Models.Movie> Movies
    {
        get { return Set<Models.Movie>(); }
    }
}
 */