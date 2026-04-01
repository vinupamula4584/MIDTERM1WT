using Microsoft.AspNetCore.Mvc;
using MIDTERM1WT.DTOs;
using MIDTERM1WT.Models;
using MIDTERM1WT.Repositories;

namespace MIDTERM1WT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IRepository _repository;

        public MoviesController(IRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<object> GetAllMovies(int pageNumber = 1, int pageSize = 5)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 5;

            var allMovies = _repository.GetAll().ToList();
            int totalRecords = allMovies.Count;
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            var movies = allMovies
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new MovieReadDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseYear = m.ReleaseYear,
                    Genre = m.Genre,
                    ImgUrl = m.ImgUrl
                })
                .ToList();

            var result = new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data = movies
            };

            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult<MovieReadDto> GetMovieById(int id)
        {
            var movie = _repository.GetById(id);

            if (movie == null)
                return NotFound();

            var dto = new MovieReadDto
            {
                Id = movie.Id,
                Title = movie.Title,
                ReleaseYear = movie.ReleaseYear,
                Genre = movie.Genre,
                ImgUrl = movie.ImgUrl
            };

            return Ok(dto);
        }

        [HttpPost]
        public ActionResult<MovieReadDto> CreateMovie(MovieCreateDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var movie = new Movie
            {
                Title = createDto.Title,
                ReleaseYear = createDto.ReleaseYear,
                Genre = createDto.Genre,
                ImgUrl = createDto.ImgUrl
            };

            _repository.Add(movie);
            _repository.Save();

            var readDto = new MovieReadDto
            {
                Id = movie.Id,
                Title = movie.Title,
                ReleaseYear = movie.ReleaseYear,
                Genre = movie.Genre,
                ImgUrl = movie.ImgUrl
            };

            return CreatedAtAction(nameof(GetMovieById), new { id = movie.Id }, readDto);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateMovie(int id, MovieUpdateDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var movie = _repository.GetById(id);

            if (movie == null)
                return NotFound();

            movie.Title = updateDto.Title;
            movie.ReleaseYear = updateDto.ReleaseYear;
            movie.Genre = updateDto.Genre;
            movie.ImgUrl = updateDto.ImgUrl;

            _repository.Update(movie);
            _repository.Save();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteMovie(int id)
        {
            var movie = _repository.GetById(id);

            if (movie == null)
                return NotFound();

            _repository.Delete(movie);
            _repository.Save();

            return NoContent();
        }
    }
}