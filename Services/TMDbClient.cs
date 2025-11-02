using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using CultureApi.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CultureApi.Services
{
    public class TMDbClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public TMDbClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["TMDb:ApiKey"];
        }

        public async Task<List<MovieDetails>> GetMovieDetailsAsync(string title, int limit = 10)
        {
            var searchResponse = await _httpClient.GetStringAsync($"https://api.themoviedb.org/3/search/movie?query={title}&api_key={_apiKey}");
            var searchResult = JsonConvert.DeserializeObject<TMDbSearchResult<MovieDetails>>(searchResponse);

            if (searchResult.Results.Count == 0)
            {
                return new List<MovieDetails>(); // If no results, return an empty list
            }

            var movieDetailsList = new List<MovieDetails>();

            foreach (var result in searchResult.Results.Take(limit))
            {
                var movieResponse = await _httpClient.GetStringAsync($"https://api.themoviedb.org/3/movie/{result.Id}?api_key={_apiKey}&append_to_response=credits");
                var movieDetails = JsonConvert.DeserializeObject<MovieDetails>(movieResponse);

                if (movieDetails != null)
                {
                    movieDetails.Title = result.Title;

                    // Extract directors from the crew list
                    var credits = JObject.Parse(movieResponse)["credits"];
                    var directors = credits["crew"].Where(c => c["job"].ToString() == "Director").Select(c => c["name"].ToString());
                    movieDetails.Director = string.Join(", ", directors);

                    // Extract genres
                    var genreArray = JObject.Parse(movieResponse)["genres"];
                    foreach (JObject genreObject in genreArray)
                    {
                        string genreName = (string)genreObject["name"];
                        movieDetails.Genre.Add(genreName);
                    }

                    movieDetailsList.Add(movieDetails);
                }
            }

            return movieDetailsList;
        }

        public async Task<List<TVSeriesDetails>> GetTVSeriesDetailsAsync(string title, int limit = 10)
        {
            var searchResponse = await _httpClient.GetStringAsync($"https://api.themoviedb.org/3/search/tv?query={title}&api_key={_apiKey}");
            var searchResult = JsonConvert.DeserializeObject<TMDbSearchResult<TVSeriesDetails>>(searchResponse);

            if (searchResult.Results.Count == 0)
            {
                return new List<TVSeriesDetails>(); // Return empty list if no results
            }

            var seriesDetailsList = new List<TVSeriesDetails>();

            foreach (var result in searchResult.Results.Take(limit))
            {
                var seriesResponse = await _httpClient.GetStringAsync($"https://api.themoviedb.org/3/tv/{result.Id}?api_key={_apiKey}&append_to_response=credits");
                var seriesDetails = JsonConvert.DeserializeObject<TVSeriesDetails>(seriesResponse);

                if (seriesDetails != null)
                {
                    seriesDetails.Title = result.Title;

                    // Extract genres
                    var seriesObject = JObject.Parse(seriesResponse);
                    var genreArray = seriesObject["genres"];
                    foreach (JObject genreObject in genreArray)
                    {
                        string genreName = (string)genreObject["name"];
                        seriesDetails.Genre.Add(genreName);
                    }

                    seriesDetailsList.Add(seriesDetails);
                }
            }

            return seriesDetailsList;
        }

        public async Task<MovieDetails> GetMovieDetailsByIdAsync(string id)
        {
            var movieResponse = await _httpClient.GetStringAsync($"https://api.themoviedb.org/3/movie/{id}?api_key={_apiKey}&append_to_response=credits");
            var movieDetails = JsonConvert.DeserializeObject<MovieDetails>(movieResponse);

            if (movieDetails == null)
            {
                return null; // If no details found, return null
            }

            // Extract directors from the crew list
            var credits = JObject.Parse(movieResponse)["credits"];
            var directors = credits["crew"].Where(c => c["job"].ToString() == "Director").Select(c => c["name"].ToString());
            movieDetails.Director = string.Join(", ", directors);

            // Extract genres
            var genreArray = JObject.Parse(movieResponse)["genres"];
            foreach (JObject genreObject in genreArray)
            {
                string genreName = (string)genreObject["name"];
                movieDetails.Genre.Add(genreName);
            }

            return movieDetails;
        }

        public async Task<TVSeriesDetails> GetTVSeriesDetailsByIdAsync(string id)
        {
            var seriesResponse = await _httpClient.GetStringAsync($"https://api.themoviedb.org/3/tv/{id}?api_key={_apiKey}&append_to_response=credits");
            var seriesDetails = JsonConvert.DeserializeObject<TVSeriesDetails>(seriesResponse);

            if (seriesDetails == null)
            {
                return null; // If no details found, return null
            }

            // Extract genres
            var seriesObject = JObject.Parse(seriesResponse);
            var genreArray = seriesObject["genres"];
            foreach (JObject genreObject in genreArray)
            {
                string genreName = (string)genreObject["name"];
                seriesDetails.Genre.Add(genreName);
            }

            return seriesDetails;
        }
    }
}
