using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using CultureApi.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;

namespace CultureApi.Services
{
    public class SpotifyClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _clientId;
        private readonly string _clientSecret;

        public SpotifyClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _clientId = configuration["Spotify:ClientId"];
            _clientSecret = configuration["Spotify:ClientSecret"];
        }

        private async Task<string> GetAccessTokenAsync()
        {
            var authToken = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authToken);

            var requestBody = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "grant_type", "client_credentials" }
            });

            var response = await _httpClient.PostAsync("https://accounts.spotify.com/api/token", requestBody);
            var responseBody = await response.Content.ReadAsStringAsync();
            var tokenResponse = JObject.Parse(responseBody);

            return tokenResponse["access_token"].ToString();
        }

        public async Task<List<TrackSearchResult>> GetTrackDetailsAsync(string title, int limit = 10)
        {
            var accessToken = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var searchResponse = await _httpClient.GetStringAsync($"https://api.spotify.com/v1/search?q={title}&type=track&limit={limit}");
            var searchResult = JObject.Parse(searchResponse);
            var tracks = searchResult["tracks"]["items"].Take(limit);

            var trackDetailsList = tracks.Select(track => new TrackSearchResult
            {
                Id = track["id"].ToString(),
                Title = track["name"].ToString(),
                Artist = string.Join(", ", track["artists"].Select(a => a["name"].ToString())),
                Album = track["album"]["name"]?.ToString(),
                ReleaseDate = track["album"]["release_date"]?.ToString(),
            }).ToList();

            return trackDetailsList;
        }

        public async Task<List<AlbumSearchResult>> GetAlbumDetailsAsync(string title, int limit = 10)
        {
            var accessToken = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var searchResponse = await _httpClient.GetStringAsync($"https://api.spotify.com/v1/search?q={title}&type=album&limit={limit}");
            var searchResult = JObject.Parse(searchResponse);
            var albums = searchResult["albums"]["items"].Take(limit);

            var albumDetailsList = albums.Select(album => new AlbumSearchResult
            {
                Id = album["id"].ToString(),
                Title = album["name"].ToString(),
                Artist = string.Join(", ", album["artists"].Select(a => a["name"].ToString())),
                ReleaseDate = album["release_date"]?.ToString(),
            }).ToList();

            return albumDetailsList;
        }


        public async Task<SongDetails> GetSongDetailsByIdAsync(string id)
        {
            var accessToken = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var trackResponse = await _httpClient.GetStringAsync($"https://api.spotify.com/v1/tracks/{id}");
            var track = JObject.Parse(trackResponse);

            var trackDetails = new SongDetails
            {
                Title = track["name"].ToString(),
                Artist = string.Join(", ", track["artists"].Select(a => a["name"].ToString())),
                Album = track["album"]["name"]?.ToString(),
                ReleaseDate = track["album"]["release_date"]?.ToString(),
            };

            return trackDetails;
        }

        public async Task<AlbumDetails> GetAlbumDetailsByIdAsync(string id)
        {
            var accessToken = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var albumResponse = await _httpClient.GetStringAsync($"https://api.spotify.com/v1/albums/{id}");
            var album = JObject.Parse(albumResponse);

            var albumDetails = new AlbumDetails
            {
                Title = album["name"].ToString(),
                Artist = string.Join(", ", album["artists"].Select(a => a["name"].ToString())),
                ReleaseDate = album["release_date"]?.ToString(),
                // Add other album properties if available
            };

            return albumDetails;
        }

    }
}
