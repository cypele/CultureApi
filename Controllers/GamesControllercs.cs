using CultureApi.Models;
using CultureApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Swashbuckle.AspNetCore.Annotations;

namespace CultureApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly IGDBClient _igdbClient;
        private readonly ILogger<GamesController> _logger;
        private readonly MongoDbService _mongoService;

        public GamesController(IGDBClient igdbClient, ILogger<GamesController> logger, MongoDbService mongoService)
        {
            _igdbClient = igdbClient ?? throw new ArgumentNullException(nameof(igdbClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mongoService = mongoService ?? throw new ArgumentNullException(nameof(mongoService));
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Gets all games", Description = "Retrieves a list of all games from the database.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllGames()
        {
            try
            {
                var games = await _mongoService.GetGamesAsync();

                if (games == null || games.Count == 0)
                {
                    return NotFound("No games found.");
                }

                return Ok(games);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving the game list.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the game list. Please try again later.");
            }
        }

        [HttpGet("search")]
        [SwaggerOperation(Summary = "Searches for games by title", Description = "Searches for games by their title using the IGDB API.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchGames([FromQuery] string title)
        {
            try
            {
                if (string.IsNullOrEmpty(title))
                {
                    return BadRequest("The game title cannot be empty.");
                }

                int limit = 10;

                var gameResults = await _igdbClient.GetGameDetailsAsync(title, limit);

                var results = new
                {
                    Games = gameResults.Select(g => new { g.Id, g.Title, g.Developer, g.Summary, g.Genre })
                };

                if (!gameResults.Any())
                {
                    return NotFound("No results found for the given title.");
                }

                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while searching for games.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while searching for games. Please try again later.");
            }
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Adds a new game to the database", Description = "Adds a new game to the database by retrieving its details from the IGDB API using its ID.")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostGame([FromBody] string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest("Invalid game ID.");
                }

                var igdbGameDetails = await _igdbClient.GetGameDetailsByIdAsync(id);

                if (igdbGameDetails == null)
                {
                    return NotFound("No game found with the given ID.");
                }

                var newGameDetails = new GameDetails
                {
                    Title = igdbGameDetails.Title,
                    Overview = igdbGameDetails.Summary,
                    Genre = igdbGameDetails.Genre.FirstOrDefault(),
                };

                await _mongoService.CreateGameAsync(newGameDetails);

                return CreatedAtAction(nameof(GetAllGames), new { id = newGameDetails.Id }, newGameDetails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding the game.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while adding the game. Please try again later.");
            }
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Deletes a game from the database", Description = "Deletes a game from the database using its ID.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteGame(string id)
        {
            try
            {
                await _mongoService.DeleteGameAsync(id);
                return Ok("Game deleted from database.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the game.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the game. Please try again later.");
            }
        }
    }
}
