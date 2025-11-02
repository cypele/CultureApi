using CultureApi.Models;
using CultureApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CultureApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly TMDbClient _tmdbClient;
        private readonly ILogger<MoviesController> _logger;
        private readonly MongoDbService _mongoService;

        public MoviesController(TMDbClient tmdbClient, ILogger<MoviesController> logger, MongoDbService mongoService)
        {
            _tmdbClient = tmdbClient ?? throw new ArgumentNullException(nameof(tmdbClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mongoService = mongoService ?? throw new ArgumentNullException(nameof(mongoService));
        }

        /// <summary>
        /// Gets all movies.
        /// </summary>
        /// <returns>A list of movies</returns>
        [HttpGet]
        [SwaggerOperation(Summary = "Gets all movies", Description = "Retrieves a list of all movies from the database.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllMovies()
        {
            try
            {
                var movies = await _mongoService.GetMoviesAsync();

                if (movies == null || movies.Count == 0)
                {
                    return NotFound("No movies found.");
                }

                return Ok(movies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving the movie list.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the movie list. Please try again later.");
            }
        }

        /// <summary>
        /// Searches for movies by title.
        /// </summary>
        /// <param name="title">The title of the movie to search for</param>
        /// <returns>A list of matching movies</returns>
        [HttpGet("search")]
        [SwaggerOperation(Summary = "Searches for movies by title", Description = "Searches for movies by their title using the TMDb API.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchMovies([FromQuery] string title)
        {
            try
            {
                if (string.IsNullOrEmpty(title))
                {
                    return BadRequest("Movie title cannot be empty.");
                }

                int limit = 10; // Set limit to 10

                var movieResults = await _tmdbClient.GetMovieDetailsAsync(title);

                var results = new
                {
                    Movies = movieResults.Select(m => new { m.Id, m.Title, m.Director, m.Overview, m.Genre }),
                };

                if (!movieResults.Any())
                {
                    return NotFound("No results found for the given title.");
                }

                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while searching for movies.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while searching for movies. Please try again later.");
            }
        }

        /// <summary>
        /// Adds a new movie to the database.
        /// </summary>
        /// <param name="id">The ID of the movie to add</param>
        /// <returns>The added movie</returns>
        [HttpPost]
        [SwaggerOperation(Summary = "Adds a new movie to the database", Description = "Adds a new movie to the database by retrieving its details from the TMDb API using its ID.")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostMovie([FromBody] string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest("Invalid movie ID.");
                }

                // Obtain movie details from TMDb using the ID
                var movieDetails = await _tmdbClient.GetMovieDetailsByIdAsync(id);

                if (movieDetails == null)
                {
                    return NotFound("No movie found with the given ID.");
                }

                // Create a new MovieDetails object to save in MongoDB
                var newMovieDetails = new MovieDetails
                {
                    Title = movieDetails.Title,
                    Overview = movieDetails.Overview,
                    Director = movieDetails.Director,
                    Genre = movieDetails.Genre,
                };

                // Add the new movie to MongoDB
                await _mongoService.CreateMovieAsync(newMovieDetails);

                // Return HTTP 201 Created with the created resource
                return CreatedAtAction(nameof(GetAllMovies), new { id = newMovieDetails.Id }, newMovieDetails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding the movie.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while adding the movie. Please try again later.");
            }
        }

        /// <summary>
        /// Deletes a movie by ID.
        /// </summary>
        /// <param name="id">The ID of the movie to delete</param>
        /// <returns>A status message</returns>
        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Deletes a movie by ID", Description = "Deletes a movie from the database using its ID.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteMovie(string id)
        {
            try
            {
                await _mongoService.DeleteMovieAsync(id);
                return Ok("Movie deleted from database.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the movie.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the movie. Please try again later.");
            }
        }
    }
}
