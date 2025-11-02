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
    public class MusicController : ControllerBase
    {
        private readonly SpotifyClient _spotifyClient;
        private readonly MongoDbService _mongoService;
        private readonly ILogger<MusicController> _logger;

        public MusicController(SpotifyClient spotifyClient, MongoDbService mongoService, ILogger<MusicController> logger)
        {
            _spotifyClient = spotifyClient ?? throw new ArgumentNullException(nameof(spotifyClient));
            _mongoService = mongoService ?? throw new ArgumentNullException(nameof(mongoService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Gets all music (songs and albums).
        /// </summary>
        /// <returns>A list of songs and albums</returns>
        [HttpGet]
        [SwaggerOperation(Summary = "Gets all music", Description = "Retrieves a list of all songs and albums from the database.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllMusic()
        {
            try
            {
                var allSongs = await _mongoService.GetSongsAsync();
                var allAlbums = await _mongoService.GetAlbumsAsync();

                var results = new
                {
                    Songs = allSongs.Select(s => new { s.Id, s.Title, s.Artist, s.Album, s.ReleaseDate }),
                    Albums = allAlbums.Select(a => new { a.Id, a.Title, a.Artist, a.ReleaseDate })
                };

                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Wystąpił błąd podczas pobierania wszystkich utworów i albumów.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Wystąpił błąd podczas pobierania wszystkich utworów i albumów. Spróbuj ponownie później.");
            }
        }

        /// <summary>
        /// Searches for music by title.
        /// </summary>
        /// <param name="title">The title of the song or album to search for</param>
        /// <returns>A list of matching songs and albums</returns>
        [HttpGet("search")]
        [SwaggerOperation(Summary = "Searches for music by title", Description = "Searches for music (songs and albums) by their title using the Spotify API.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchMusic([FromQuery] string title)
        {
            try
            {
                if (string.IsNullOrEmpty(title))
                {
                    return BadRequest("Tytuł utworu lub albumu nie może być pusty.");
                }

                int limit = 10; // Ustawiamy limit na 10

                var trackResults = await _spotifyClient.GetTrackDetailsAsync(title, limit);
                var albumResults = await _spotifyClient.GetAlbumDetailsAsync(title, limit);

                var results = new
                {
                    Tracks = trackResults.Select(t => new { t.Id, t.Title, t.Artist, t.Album, t.ReleaseDate }),
                    Albums = albumResults.Select(a => new { a.Id, a.Title, a.Artist, a.ReleaseDate })
                };

                if (!trackResults.Any() && !albumResults.Any())
                {
                    return NotFound("Nie znaleziono żadnych wyników dla podanego tytułu.");
                }

                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Wystąpił błąd podczas wyszukiwania muzyki.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Wystąpił błąd podczas wyszukiwania muzyki. Spróbuj ponownie później.");
            }
        }

        /// <summary>
        /// Adds a new song or album to the database.
        /// </summary>
        /// <param name="request">The request containing the ID and type (track or album) of the item to add</param>
        /// <returns>A status message</returns>
        [HttpPost]
        [SwaggerOperation(Summary = "Adds a new song or album to the database. Type = track/album", Description = "Adds a new song or album to the database by retrieving its details from the Spotify API using its ID.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddMusic([FromBody] AddMusicRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Id) || string.IsNullOrEmpty(request.Type))
                {
                    return BadRequest("Niepoprawne żądanie. Upewnij się, że wprowadzono ID i typ pozycji.");
                }

                if (request.Type.ToLower() == "track")
                {
                    var trackDetails = await _spotifyClient.GetSongDetailsByIdAsync(request.Id);
                    if (trackDetails == null)
                    {
                        return NotFound("Nie znaleziono utworu o podanym ID.");
                    }

                    await _mongoService.CreateSongsAsync(trackDetails);
                    return Ok("Utwór został pomyślnie dodany do bazy danych.");
                }
                else if (request.Type.ToLower() == "album")
                {
                    var albumDetails = await _spotifyClient.GetAlbumDetailsByIdAsync(request.Id);
                    if (albumDetails == null)
                    {
                        return NotFound("Nie znaleziono albumu o podanym ID.");
                    }

                    await _mongoService.CreateAlbumAsync(albumDetails);
                    return Ok("Album został pomyślnie dodany do bazy danych.");
                }
                else
                {
                    return BadRequest("Niepoprawny typ pozycji. Dozwolone wartości to 'track' lub 'album'.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Wystąpił błąd podczas dodawania muzyki do bazy danych.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Wystąpił błąd podczas dodawania muzyki do bazy danych. Spróbuj ponownie później.");
            }
        }

        /// <summary>
        /// Deletes a song or album by ID.
        /// </summary>
        /// <param name="id">The ID of the song or album to delete</param>
        /// <param name="type">The type of the item to delete (track or album)</param>
        /// <returns>A status message</returns>
        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Deletes a song or album by ID", Description = "Deletes a song or album from the database using its ID.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteMusic(string id, string type)
        {
            try
            {
                if (type.ToLower() == "track")
                {
                    await _mongoService.DeleteSongAsync(id);
                    return Ok("Song deleted from database.");
                }
                else if (type.ToLower() == "album")
                {
                    await _mongoService.DeleteAlbumAsync(id);
                    return Ok("Album deleted from database.");
                }
                else
                {
                    return BadRequest("Niepoprawny typ pozycji. Dozwolone wartości to 'track' lub 'album'.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the movie.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the movie. Please try again later.");
            }
        }
    }
}
