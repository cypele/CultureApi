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
    public class TVSeriesController : ControllerBase
    {
        private readonly TMDbClient _tmdbClient;
        private readonly ILogger<TVSeriesController> _logger;
        private readonly MongoDbService _mongoService;

        public TVSeriesController(TMDbClient tmdbClient, ILogger<TVSeriesController> logger, MongoDbService mongoService)
        {
            _tmdbClient = tmdbClient ?? throw new ArgumentNullException(nameof(tmdbClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mongoService = mongoService ?? throw new ArgumentNullException(nameof(mongoService));
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Gets all TV series", Description = "Retrieves a list of all TV series from the database.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllSeries()
        {
            try
            {
                var tvSeries = await _mongoService.GetTvSeriesAsync();

                if (tvSeries == null || tvSeries.Count == 0)
                {
                    return NotFound("Nie znaleziono żadnych seriali.");
                }

                return Ok(tvSeries);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Wystąpił błąd podczas pobierania listy seriali.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Wystąpił błąd podczas pobierania listy seriali. Spróbuj ponownie później.");
            }
        }

        [HttpGet("search")]
        [SwaggerOperation(Summary = "Searches for TV series by title", Description = "Searches for TV series by their title using the TMDb API.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchTVSeries([FromQuery] string title)
        {
            try
            {
                if (string.IsNullOrEmpty(title))
                {
                    return BadRequest("Tytuł serialu nie może być pusty.");
                }

                int limit = 10;

                var seriesResults = await _tmdbClient.GetTVSeriesDetailsAsync(title, limit);

                var results = new
                {
                    Series = seriesResults.Select(s => new { s.Id, s.Title, s.Overview, s.Genre, s.origin_country }),
                };

                if (!seriesResults.Any())
                {
                    return NotFound("Nie znaleziono żadnych wyników dla podanego tytułu.");
                }

                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Wystąpił błąd podczas wyszukiwania seriali.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Wystąpił błąd podczas wyszukiwania seriali. Spróbuj ponownie później.");
            }
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Adds a new TV series to the database", Description = "Adds a new TV series to the database by retrieving its details from the TMDb API using its ID.")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostTVSeries([FromBody] string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest("Nieprawidłowy ID serialu.");
                }

                var tvSeriesDetails = await _tmdbClient.GetTVSeriesDetailsByIdAsync(id);

                if (tvSeriesDetails == null)
                {
                    return NotFound("Nie znaleziono serialu o podanym ID.");
                }

                var newTvSeriesDetails = new TVSeriesDetails
                {
                    Title = tvSeriesDetails.Title,
                    Overview = tvSeriesDetails.Overview,
                    origin_country = tvSeriesDetails.origin_country,
                    Genre = tvSeriesDetails.Genre,
                };

                await _mongoService.CreateTvSeriesAsync(newTvSeriesDetails);

                return CreatedAtAction(nameof(GetAllSeries), new { id = newTvSeriesDetails.Id }, newTvSeriesDetails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Wystąpił błąd podczas dodawania serialu.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Wystąpił błąd podczas dodawania serialu. Spróbuj ponownie później.");
            }
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Deletes a TV series by ID", Description = "Deletes a TV series from the database using its ID.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteTVSeries(string id)
        {
            try
            {
                await _mongoService.DeleteTVSeriesAsync(id);
                return Ok("TVSeries deleted from database.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the movie.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the movie. Please try again later.");
            }
        }
    }
}
