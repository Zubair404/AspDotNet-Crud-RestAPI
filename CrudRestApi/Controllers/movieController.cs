using CrudRestApi.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudRestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class movieController : ControllerBase
    {
        public readonly MovieDbContext context;
        public movieController(MovieDbContext movieDbContext)
        {
            this.context = movieDbContext;
        }

        [HttpGet]
        public IActionResult GetMovies()
        {
            var movies = context.Movies.OrderByDescending(m => m.Id).ToList();
            return Ok(movies);
        }

        [HttpGet("{id}")]
        public IActionResult GetMovie(int id)
        {
            var movie = context.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }
            return Ok(movie);
        }
        [HttpPost]
        public IActionResult CreateMovie(Models.MovieDto movieDto)
        {
            var movie = new Models.Movie
            {
                Title = movieDto.Title,
                MovieDetail = new Models.MovieDetail
                {
                    Description = movieDto.Description,
                    Director = movieDto.Director,
                    ReleaseDate = movieDto.ReleaseDate,
                    MovieId = movieDto.MovieId
                }
            };
            context.Movies.Add(movie);
            context.SaveChanges();
            //return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
            return Ok(movie);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateMovie(int id, Models.MovieDto movieDto)
        {
            var movie = context.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }
            movie.Title = movieDto.Title;
            if (movie.MovieDetail != null)
            {
                movie.MovieDetail.Description = movieDto.Description;
                movie.MovieDetail.Director = movieDto.Director;
                movie.MovieDetail.ReleaseDate = movieDto.ReleaseDate;
                movie.MovieDetail.MovieId = movieDto.MovieId;
            }
            else
            {
                movie.MovieDetail = new Models.MovieDetail
                {
                    Description = movieDto.Description,
                    Director = movieDto.Director,
                    ReleaseDate = movieDto.ReleaseDate,
                    MovieId = movieDto.MovieId
                };
            }
            context.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteMovie(int id)
        {
            var movie = context.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }
            context.Movies.Remove(movie);
            context.SaveChanges();
            return Ok();
        }
    }
}
