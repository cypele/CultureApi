using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using CultureApi.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CultureApi.Services
{
    public class IGDBClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private string _accessToken;

        public IGDBClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _clientId = configuration["IGDB:ClientId"];
            _clientSecret = configuration["IGDB:ClientSecret"];
        }

        private async Task AuthenticateAsync()
        {
            var tokenResponse = await _httpClient.PostAsync("https://id.twitch.tv/oauth2/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "client_id", _clientId },
                { "client_secret", _clientSecret },
                { "grant_type", "client_credentials" }
            }));

            tokenResponse.EnsureSuccessStatusCode();

            var tokenContent = await tokenResponse.Content.ReadAsStringAsync();
            var tokenData = JsonConvert.DeserializeObject<dynamic>(tokenContent);
            _accessToken = tokenData.access_token;

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
            _httpClient.DefaultRequestHeaders.Add("Client-ID", _clientId);
        }

        public async Task<List<IGDBGameDetails>> GetGameDetailsAsync(string title, int limit = 10)
        {
            await AuthenticateAsync();

            var query = $"fields id,name,summary,genres.name,involved_companies.company.name; search \"{title}\"; limit {limit};";
            var response = await _httpClient.PostAsync("https://api.igdb.com/v4/games", new StringContent(query));
            response.EnsureSuccessStatusCode();

            var responseData = await response.Content.ReadAsStringAsync();
            var games = JsonConvert.DeserializeObject<List<IGDBGameDetails>>(responseData);

            foreach (var game in games)
            {

                game.Genre = game.Genres?.Select(g => g.Name).ToList() ?? new List<string>();
                game.Developer = game.InvolvedCompanies?.FirstOrDefault()?.Company?.Name ?? string.Empty;
            }

            return games;
        }

        public async Task<IGDBGameDetails> GetGameDetailsByIdAsync(string id)
        {
            await AuthenticateAsync();

            var query = $"fields id,name,summary,genres.name,involved_companies.company.name; where id = {id};";
            var response = await _httpClient.PostAsync("https://api.igdb.com/v4/games", new StringContent(query));
            response.EnsureSuccessStatusCode();

            var responseData = await response.Content.ReadAsStringAsync();
            var games = JsonConvert.DeserializeObject<List<IGDBGameDetails>>(responseData);

            var gameDetails = games.FirstOrDefault();
            if (gameDetails != null)
            {

                gameDetails.Genre = gameDetails.Genres?.Select(g => g.Name).ToList() ?? new List<string>();
                gameDetails.Developer = gameDetails.InvolvedCompanies?.FirstOrDefault()?.Company?.Name ?? string.Empty;
            }

            return gameDetails;
        }
    }
}
