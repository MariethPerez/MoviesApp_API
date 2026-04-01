// TODO: Marieth Perez Zevallos
// TODO: 9016702

using Microsoft.AspNetCore.Mvc;
using MoviesApp.DTO;
using MoviesApp.Models;
using MoviesApp.Repository;

namespace MoviesApp.Controllers
{
    [Route("api/movies")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        // TODO: REMOVE this in-memory list completely.
        // TODO: Replace it with a Repository injected through the constructor.
        //public List<Movie> Movies = new List<Movie>();


        //API
        private readonly IMovieRepository _repo;

        public MoviesController(IMovieRepository repo)
        {
            _repo = repo;
        }

                // GET /api/movies?pageNumber=1&pageSize=5
        [HttpGet]
        public ActionResult GetAll(int pageNumber = 1, int pageSize = 5)
        {
            int totalRecords = _repo.Count();
            int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            int skip = (pageNumber - 1) * pageSize;

            var movies = _repo.GetAll(skip, pageSize);

            var data = movies.Select(m => new MovieReadDto
            {
                Id = m.Id,
                Title = m.Title,
                ReleaseYear = m.ReleaseYear,
                Genre = m.Genre,
                ImgUrl = m.ImgUrl
            }).ToList();

            return Ok(new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data
            });
        }

        // GET /api/movies/{id}
        [HttpGet("{id}")]
        public ActionResult<MovieReadDto> GetById(int id)
        {
            var movie = _repo.GetById(id);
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

        // POST /api/movies
        [HttpPost]
        public ActionResult<MovieReadDto> Create([FromBody] MovieCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var movie = new Movie
            {
                Title = dto.Title,
                ReleaseYear = dto.ReleaseYear,
                Genre = dto.Genre,
                ImgUrl = dto.ImgUrl
            };

            _repo.Add(movie);
            _repo.Save();

            var readDto = new MovieReadDto
            {
                Id = movie.Id,
                Title = movie.Title,
                ReleaseYear = movie.ReleaseYear,
                Genre = movie.Genre,
                ImgUrl = movie.ImgUrl
            };

            return CreatedAtAction(nameof(GetById), new { id = movie.Id }, readDto);
        }

        // PUT /api/movies/{id}
        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] MovieUpdateDto dto)
        {
            var movie = _repo.GetById(id);
            if (movie == null)
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            movie.Title = dto.Title;
            movie.ReleaseYear = dto.ReleaseYear;
            movie.Genre = dto.Genre;
            movie.ImgUrl = dto.ImgUrl;

            _repo.Update(movie);
            _repo.Save();

            return NoContent();
        }

        // DELETE /api/movies/{id}
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var movie = _repo.GetById(id);
            if (movie == null)
                return NotFound();

            _repo.Delete(id);
            _repo.Save();

            return NoContent();
        }
    }
}
